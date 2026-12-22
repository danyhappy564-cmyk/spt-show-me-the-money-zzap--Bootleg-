<p align="center">
  <a href="README.md"><img alt="한국어" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%95%9C%EA%B5%AD%EC%96%B4%EB%A1%9C%20%EB%B3%B4%EA%B8%B0-6e7681?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English (this page)" src="https://img.shields.io/badge/English-This%20page-1f6feb?style=for-the-badge"></a>
</p>

### ⚠️ IMPORTANT NOTICE / DISCLAIMER

- **Original Author:** swiftxp-hub (4.1 port reference: mattpsvreis)
- **Original Repository:** spt-show-me-the-money
- **Original Link:** https://github.com/swiftxp-hub/spt-show-me-the-money
- **License:** See upstream repository
- **This Port By:** R_F (danyhappy564-cmyk) — unofficial, AI-assisted port. Not affiliated with or endorsed by the original author.

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## Changelog

The full changelog (2 entries) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

Detailed notes from before 3.0.0 are in [`changelog/DETAILS.md`](changelog/DETAILS.md) (Korean).

# Show Me The Money

Hover over an item to see which trader pays the most for it and what it sells for on the flea market.

**Built for SPT 5.0**

On SPT 4.1, use the [previous release (4.1(fix1))](https://github.com/danyhappy564-cmyk/spt-show-me-the-money-zzap--Bootleg-/releases/tag/4.1%28fix1%29). Its source is on the [`4.1` branch](https://github.com/danyhappy564-cmyk/spt-show-me-the-money-zzap--Bootleg-/tree/refs/heads/4.1).

Original: [swiftxp-hub/spt-show-me-the-money](https://github.com/swiftxp-hub/spt-show-me-the-money)

## What it shows

- **Trader price**: the trader that pays the most at your current loyalty, and the amount.
- **Flea price**: the average of the offers on your server, refreshed every 5 minutes.
- **Price per slot**: for items that take more than one slot.
- **Weapon mods and armor plates**: the value of installed parts and plates, added up separately.
- **Colors**: from grey to orange, by price per slot. Ammunition uses penetration power instead of price.
- **Instant flea sales**: items you list on the flea market sell without the wait. The money still arrives by messenger. You can turn this off, see "Server settings".

## F12 settings

| Section | Setting | Default |
|---|---|---|
| 1. Main settings | Turn the mod, trader price, flea price, price per slot, weapon mods and armor plates on or off | all on |
| | Traders to ignore (names or IDs, separated by commas) | none |
| | Tooltip delay (seconds) | 0 |
| 2. Currency conversion | Only traders that pay in roubles | off |
| 3. Appearance | Best trade color, font size, italics | white, Smaller, off |
| 4. Color coding | On/off, mode, the limits and color of each tier | on |
| 5. Flea market | Show the price even if you cannot sell the item on the flea | off |
| | Multiplier for the average price | 1.0 |
| | Include tax, show tax, show tax only while a key is held (Left Alt) | off |
| | Minutes between price updates, update during raids | 5, off |
| | "Update now" button | |

## Server settings

The first server start creates `instant-flea-sell.json` in the server mod folder.

| Setting | Default | Meaning |
|---|---|---|
| `Enabled` | `true` | Your flea offers sell right away. This includes offers you list by hand |
| `ChargeFees` | `true` | The sales fee is still charged |
| `OutOfRaidCheckIntervalSeconds` | `10` | Seconds between sale checks outside a raid. `0` keeps SPT's own value |

## Installation

Unpack `ShowMeTheMoney-3.0.0.zip` into your SPT folder. Client and server belong together.

| Part | Location |
|---|---|
| Client | `BepInEx\plugins\com.swiftxp.spt.showmethemoney\` |
| Server | `SPT_Runtime\user\mods\com.swiftxp.spt.showmethemoney\` |

Without the server part there are no flea prices. Trader prices still work.

## Build

```
dotnet build Sources/Server -c Release
```

This builds the client too and creates `release/ShowMeTheMoney-<version>.zip`. No game install or submodule is needed.

## License

Original by SwiftXP, MIT. See [LICENSE.md](LICENSE.md).
