using System;
using System.Collections.Generic;
using System.Linq;
using EFT;
using EFT.InventoryLogic;
using EFT.Trading;
using SwiftXP.SPT.Common.ConfigurationManager;
using SwiftXP.SPT.Common.Constants;
using SwiftXP.SPT.Common.Sessions;
using SwiftXP.SPT.ShowMeTheMoney.Client.Contexts.Holders;
using SwiftXP.SPT.ShowMeTheMoney.Client.Data;
using SwiftXP.SPT.ShowMeTheMoney.Client.Extensions;
using SwiftXP.SPT.ShowMeTheMoney.Client.Utilities;
using UnityEngine;

namespace SwiftXP.SPT.ShowMeTheMoney.Client.Services;

public class TraderPriceService
{
    private static readonly Lazy<TraderPriceService> s_instance = new(() => new TraderPriceService());

    private TraderPriceService() { }

    /// <summary>
    /// Best trader price for an item, as raw values. Held separately from <see cref="TradePrice"/>
    /// because that binds to a specific <see cref="TradeItem"/> instance, and a fresh one of those
    /// is built on every hover - so only the numbers are worth keeping.
    /// </summary>
    private readonly struct TraderQuote
    {
        public TraderQuote(string? traderId, string traderName, int singleObjectPrice, int? totalPrice,
            double? currencyCourse, string? currencyId)
        {
            TraderId = traderId;
            TraderName = traderName;
            SingleObjectPrice = singleObjectPrice;
            TotalPrice = totalPrice;
            CurrencyCourse = currencyCourse;
            CurrencyId = currencyId;
        }

        public string? TraderId { get; }

        public string TraderName { get; }

        public int SingleObjectPrice { get; }

        public int? TotalPrice { get; }

        public double? CurrencyCourse { get; }

        public string? CurrencyId { get; }

        public TradePrice ToTradePrice(TradeItem tradeItem) =>
            new(tradeItem, TraderId, TraderName, SingleObjectPrice, TotalPrice, CurrencyCourse, CurrencyId);
    }

    private readonly Dictionary<string, KeyValuePair<float, TraderQuote?>> _quoteCache = [];

    private const float CacheSeconds = 10f;

    private const int CacheLimit = 512;

    /// <summary>Drops every cached quote. Called when trader data is rebuilt.</summary>
    public void ClearCache() => _quoteCache.Clear();

    public bool GetBestTraderPrice(TradeItem tradeItem)
    {
        // Every trader is asked about the same item, so the quote only has to be worked out once
        // per item and can then be reused. Hovering back and forth between items used to redo the
        // whole thing each time - with a stack of mods that is hundreds of item clones and price
        // lookups per hover, which is what made fast hovering stutter.
        // RoublesOnly decides which traders are eligible at all, so it belongs in the key -
        // otherwise toggling it would keep serving the previous winner until the entry expired.
        bool roublesOnly = PluginContextHolder.Current!.Configuration!.RoublesOnly.IsEnabled();
        string cacheKey = $"{tradeItem.Item.Id}:{tradeItem.Item.StackObjectsCount}:{roublesOnly}";
        float now = Time.realtimeSinceStartup;

        if (_quoteCache.TryGetValue(cacheKey, out KeyValuePair<float, TraderQuote?> cached)
            && now - cached.Key < CacheSeconds)
        {
            tradeItem.TraderPrice = cached.Value?.ToTradePrice(tradeItem);
            return tradeItem.TraderPrice is not null;
        }

        TraderQuote? best = FindBestQuote(tradeItem, roublesOnly);

        if (_quoteCache.Count >= CacheLimit)
            _quoteCache.Clear();

        _quoteCache[cacheKey] = new KeyValuePair<float, TraderQuote?>(now, best);

        tradeItem.TraderPrice = best?.ToTradePrice(tradeItem);

        return tradeItem.TraderPrice is not null;
    }

    private TraderQuote? FindBestQuote(TradeItem tradeItem, bool roublesOnly)
    {
        TraderQuote? best = null;
        double bestComparePrice = 0d;

        // The single-unit item does not depend on the trader, so clone it once instead of once per
        // trader (upstream clones inside the per-trader call). For an unstacked item no clone is
        // needed at all - it already is a single unit - and its total price is by definition the
        // same as its single price, so that second lookup can go too.
        Item item = tradeItem.Item;
        bool isStacked = item.StackObjectsCount > 1;
        Item singleItem = item;

        if (isStacked)
        {
            try
            {
                singleItem = item.CloneForPricing();
                singleItem.StackObjectsCount = 1;
            }
            catch (Exception)
            {
                PluginContextHolder.Current.SptLogger?
                    .LogDebug("Could not clone the hovered item for a single-unit price. Skipping trader prices.");

                return null;
            }
        }

        foreach (Trader trader in SptSession.Session.Traders.ToManagedList())
        {
            if (!IsTraderAvailable(trader))
                continue;

            if (!TryGetTraderUserItemPrice(trader, item, singleItem, isStacked,
                    out TraderItemPrice? singleObjectPrice, out TraderItemPrice? totalPrice))
            {
                continue;
            }

            if (roublesOnly
                && singleObjectPrice!.Value.CurrencyId != SptConstants.CurrencyIds.Roubles)
            {
                continue;
            }

            string? currencyId = singleObjectPrice!.Value.CurrencyId;

            TraderQuote quote = new(
                trader.Id,
                trader.LocalizedName,
                singleObjectPrice.Value.Amount,
                totalPrice?.Amount,
                GetCurrencyCourse(trader, currencyId),
                currencyId
            );

            double comparePrice = quote.ToTradePrice(tradeItem).GetComparePriceInRouble();
            if (best is null || comparePrice > bestComparePrice)
            {
                best = quote;
                bestComparePrice = comparePrice;
            }
        }

        return best;
    }

    private bool IsTraderAvailable(Trader trader)
    {
        bool isAvailable = trader.Info.Available && !trader.Info.Disabled && trader.Info.Unlocked;
        bool isIgnored = TradersToIgnore.Any(
            x => x.Equals(trader.Id, StringComparison.OrdinalIgnoreCase)
            || x.Equals(trader.LocalizedName, StringComparison.OrdinalIgnoreCase)
            || (EnglishNames.TryGetValue(x, out string? id) && id.Equals(trader.Id, StringComparison.OrdinalIgnoreCase)));

        return isAvailable && !isIgnored;
    }

    private static bool TryGetTraderUserItemPrice(Trader trader, Item item, Item singleItem, bool isStacked,
        out TraderItemPrice? singleObjectPrice, out TraderItemPrice? totalPrice)
    {
        singleObjectPrice = null;
        totalPrice = null;

        try
        {
            singleObjectPrice = GetUserItemPrice(trader, singleItem);

            // An unstacked item's total is its single price, so skip the duplicate lookup.
            totalPrice = isStacked ? GetUserItemPrice(trader, item) : singleObjectPrice;
        }
        catch (Exception)
        {
            PluginContextHolder.Current.SptLogger?
                .LogDebug($"Could not get price from trader \"{trader.LocalizedName}\". Skipping.");
        }

        return singleObjectPrice is not null;
    }

    /// <summary>Managed copy of the game's price struct, so nothing below holds on to a game object.</summary>
    private readonly record struct TraderItemPrice(int Amount, string? CurrencyId);

    private static TraderItemPrice? GetUserItemPrice(Trader trader, Item item)
    {
        // The game logs an error for every request while the supply data is still on its way.
        if (trader.GetSupplyData() == null)
            return null;

        Il2CppSystem.Nullable<Trader.ItemPrice> price = trader.GetUserItemPrice(item);
        if (price == null || !price.HasValue)
            return null;

        Trader.ItemPrice value = price.Value;

        return new TraderItemPrice(value.Amount, value.CurrencyId.ToMongoId()?.ToString());
    }

    private static double? GetCurrencyCourse(Trader trader, string? currencyId)
    {
        if (currencyId is null)
            return null;

        // Read through the supply data: the trader's own CurrencyCourses property throws while that is missing.
        var courses = trader.GetSupplyData()?.CurrencyCourses;

        return courses != null && courses.TryGetValue(currencyId, out double course) ? course : 1;
    }

    public static TraderPriceService Instance => s_instance.Value;

    /// <summary>
    /// Traders excluded from price comparison. Assigning a new list clears the cache, since which
    /// traders are eligible decides which quote wins.
    /// </summary>
    public List<string> TradersToIgnore
    {
        get => _tradersToIgnore;
        set
        {
            _tradersToIgnore = value;
            ClearCache();
        }
    }

    private List<string> _tradersToIgnore = [];

    // 게임 언어가 영어가 아니어도 설정에 영어 이름을 적을 수 있게 한다
    private static readonly Dictionary<string, string> EnglishNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Prapor"] = "54cb50c76803fa8b248b4571",
        ["Therapist"] = "54cb57776803fa99248b456e",
        ["Fence"] = "579dc571d53a0658a154fbec",
        ["Skier"] = "58330581ace78e27b8b10cee",
        ["Peacekeeper"] = "5935c25fb3acc3127c3d8cd9",
        ["Mechanic"] = "5a7c2eca46aef81a7ca2145d",
        ["Ragman"] = "5ac3b934156ae10c4430e83c",
        ["Jaeger"] = "5c0647fdd443bc2504c2d371",
        ["Ref"] = "6617beeaa9cfa777ca915b7c",
    };
}
