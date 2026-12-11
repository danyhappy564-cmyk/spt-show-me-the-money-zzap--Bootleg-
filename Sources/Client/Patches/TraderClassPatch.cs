using System.Reflection;
using EFT;
using EFT.Trading;
using HarmonyLib;
using SwiftXP.SPT.ShowMeTheMoney.Client.Extensions;
using SwiftXP.SPT.ShowMeTheMoney.Client.Services;

namespace SwiftXP.SPT.ShowMeTheMoney.Client.Patches;

public class TraderClassPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        AccessTools.Constructor(typeof(Trader), [typeof(ITradingSession), typeof(Profile.TraderInfo)]);

    [PatchPostfix]
#pragma warning disable CA1707 // Identifiers should not contain underscores

    public static void PatchPostfix(Trader __instance)
#pragma warning restore CA1707 // Identifiers should not contain underscores

    {
        __instance.UpdateSupplyData();

        // Trader data was just rebuilt, so any cached quote may be stale - standing, supply and
        // currency courses all feed into a price.
        TraderPriceService.Instance.ClearCache();
    }
}
