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

The full changelog (1 entry) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

# Show Me The Money — Fork changes

Original: [swiftxp-hub/spt-show-me-the-money](https://github.com/swiftxp-hub/spt-show-me-the-money)
(Shows item prices and the highest-paying trader in tooltips)
4.1 port reference: [mattpsvreis/spt-show-me-the-money](https://github.com/mattpsvreis/spt-show-me-the-money)

This documents only changes made in this fork. Currently targets **SPT 4.1**.

---

## Build

```
dotnet build
```

Paths come from `SptRoot` in `Directory.Build.props`. Priority:
`Directory.Build.props.user` → `-p:SptRoot=...` → environment variable `SPT_ROOT` → default
`E:\SPT 4.1`. `Directory.Build.targets` checks that `Assembly-CSharp.dll` actually exists
there, catching path typos immediately.

Building automatically copies both components into the installation:

| Project | Deployment location |
|---|---|
| Client | `$(SptRoot)\BepInEx\plugins\com.swiftxp.spt.showmethemoney\` |
| Server | `$(SptRoot)\SPT_Runtime\user\mods\com.swiftxp.spt.showmethemoney\` |

**Without the server component**, the client calls `/showMeTheMoney/getFleaPrices` and
`/showMeTheMoney/getPartialRagfairConfig` with no handler. Server logs fill with
`처리되지 않은 응답` (unhandled response), and the mod is absent from the startup
loaded-mod list. Flea prices never appear in tooltips.

### Submodules (important)

```
git submodule update --init --recursive
```

The `Sources/Common` submodule was **restructured** for the 4.1 port. All source moved
from the repository root (`Constants/`, `Loggers/`, `Runtime/` …) under `Sources/Common/`.
Both projects' `Compile` globs use the new paths. With the submodule on an old commit,
**none** of the Common sources compile; `SptSession`, `SptConstants`,
`AppMetadata`, and loggers appear entirely missing. This looks like broken references,
but is actually a checkout issue. `Directory.Build.targets` detects it and prints the corrective command.

`.gitmodules` uses an absolute URL (`swiftxp-hub/spt-common`); a relative URL
(`../spt-common.git`) resolves **against this repository's own remote**,
pointing to the nonexistent `<포크주인>/spt-common` (fork owner's spt-common) in forks.

---

<26/09/02 Detailed changes>

- **Quick Sell flea sales still took several seconds** — Setting sale time to zero
  only makes an offer eligible to sell; actual settlement waits for the server's next
  flea-processing cycle. SPT's long default interval caused a noticeable delay despite instant selling.

  Shortened the **out-of-raid** interval to 10 seconds by default (`OutOfRaidCheckIntervalSeconds`,
  0 keeps SPT's default). Deliberately left the **in-raid** interval alone:
  the same processing also refreshes the flea market at a nontrivial cost,
  and Quick Sell is used in menus, so shortening the in-raid cycle has no purpose.

---

<26/08/31 Detailed changes>

**Features**

- **Immediate settlement for flea Quick Sell** — Quick Sell's flea path creates a real offer,
  previously waiting for SPT's ragfair simulation to mark it sold. Sets sale chance
  to 100% and sale time to 0, completing it on the next processing cycle.

  **Adjusting SPT's own sale simulation** was chosen instead of directly moving items/money:
  direct transfers require a custom route, but the client applies inventory changes only
  from its item-event route. Direct removal would leave the item on the client after
  server deletion, requiring manual synchronization. The vanilla path automatically
  keeps client state, profiles, and fees consistent.

  Two things to know: ① Proceeds arrive **through messages**, like normal completed flea sales.
  ② The server cannot distinguish Quick Sell from manually listed offers (same ragfair request),
  so this **applies to all player-listed offers**. Fees are unchanged,
  leaving exactly the same net proceeds as waiting for a sale.

  Both can be disabled in `instant-flea-sell.json`, created beside the server mod on first launch.

**Performance**

- **Recalculating trader prices from scratch on every item hover** — Profiling showed
  `SimpleTooltipShowPatch.PatchPrefix` at **19.2ms per call, 12.2% of frame time**.
  All cost was in `TraderPriceService`: deep-copying the hovered item per trader
  and looking up prices twice each — 8 traders meant 8 copies + 16 lookups.
  `ShowWeaponModsPriceInformation` repeated this for every weapon attachment,
  causing hundreds of copies when hovering a fully modified weapon.

  Three changes without changing behavior:
  - **One copy per item**, not per trader. A single-quantity item is trader-independent;
    non-stacked items need no copy and total equals unit price, eliminating the second lookup too
  - **10-second cache** of each item's best quote, stored as raw values rather than `TradePrice`
    (`TradePrice` is tied to a `TradeItem` instance recreated on each hover).
    Keyed by item id + stack count + `RoublesOnly`; cleared on trader-data rebuild
    or excluded-trader changes, avoiding stale prices after settings/reputation changes
  - Performs the tooltip filter's three `Localized()` lookups **once**, rather than every time

- **Follow-up bug from that change — never cache empty localization values.** Remembering
  localized keys is harmful if an empty string is cached:
  `string.Contains("")` is always true, so **all tooltips become insurance/checkmark
  tooltips and all price information disappears for the rest of the session**.
  Localization is not guaranteed to be loaded at the first tooltip, so unresolved keys
  are not cached and are retried later.

**Compatibility**

- **All inventory clicks stopped working with Quick Sell** — Quick Sell 2.3.0 is distributed
  as recompiled for Show Me The Money 2.7.0 and calls
  `PluginContextDataHolder.SetHoveredItem(null)` after selling. In this source tree,
  that holder is `Contexts.Holders.PluginContextHolder`, so a locally built DLL
  lacked the name Quick Sell links against.

  Hard to diagnose because it did not resemble a missing-type error: resolving Quick Sell's
  `GridItemView.OnClick` prefix failed, and the exception escaped before the original
  `OnClick`, making **all inventory clicks unresponsive** (no inspection or opening containers).
  Removing Quick Sell fixed it, making it look like a Quick Sell bug.

  Forwarded the old name to the current holder so distributed Quick Sell DLLs work unchanged.
  Only forwards `SetHoveredItem`, the sole member Quick Sell actually uses.

- **Declared mod version (2.7.0)** — No version existed anywhere in the repository, so local
  builds used MSBuild's 1.0.0 default. This becomes both the BepInEx plugin version
  (`MyPluginInfo.PLUGIN_VERSION`) and server version (`AppMetadata.Version`), causing
  Quick Sell to reject local DLLs: `missing dependencies: com.swiftxp.spt.showmethemoney (v2.6.0 or
  newer)`.

  Set to 2.7.0, identified by the README as the current source version. Declared centrally
  in `Directory.Build.props` rather than per project so client/server stay aligned;
  release builds can still override with `-p:Version=...`.

**Build**

- **Removed hardcoded reference paths** — References pointed to a manually populated
  `spt4-shared-dlls` folder three levels above the repository. Fresh clones lack it,
  making **all references silently fail and preventing builds**.

  Uses the SPT installation instead. `SPTPath` (default `E:\SPT 4.0.10`,
  overridable with `-p:SPTPath=...`) references the three folders where the installation
  keeps assemblies (`EscapeFromTarkov_Data\Managed`, `BepInEx\core`, `BepInEx\plugins\spt`).
  Also automatically copies the built plugin into that installation's plugins folder
  (skips if the path is absent, so builds still work elsewhere).

- **Submodule URL: SSH → HTTPS** — `Sources/Common` used
  `git@github.com:swiftxp-hub/spt-common.git`, making cloning fail without an SSH key
  (`Could not read from remote
  repository` at Visual Studio's submodule step). This public repository needs no credentials over HTTPS.

- Removed `Assets/toggle-tax-sample.gif` (repository size cleanup)

---

<26/09/07 Detailed changes>

- **Ported to SPT 4.1.** Merged mattpsvreis's 4.1.2 port and reapplied this fork's fixes
  on the 4.1 API. Six conflicts (`.gitmodules`, `Directory.Build.props`, `README`,
  `TraderPriceService`, client csproj, `ShowMeTheMoneyMod`) resolved as follows:

  - `TraderPriceService` — Rewrote the trader quote cache for 4.1 types: `TraderClass` →
    `Trader`, `TraderClass.GStruct300` → `Trader.ItemPrice`, `item.CloneItem()` →
    `item.CloneForPricing()` (4.1's `CloneItem` requires `IDatabaseIdGenerator`,
    so upstream added `ItemCloneUtility`). Preserved upstream's new preference
    for `trader.CurrencyCourses`, falling back to `GetSupplyData()` for exchange rates.
    Kept this fork's optimizations (one single-quantity clone **outside** the trader loop;
    no clone or second lookup for non-stacked items)

  - `InstantFleaSellService` — 4.1 injects `RagfairConfig` directly through the constructor.
    Removed obsolete `ConfigServer.GetConfig<T>()` and the accompanying `CS0618` pragma.
    `ISptLogger<T>` moved from `SPTarkov.Server.Core.Models.Utils` →
    `SPTarkov.Common.Models.Logging`; load-order constant changed from `OnLoadOrder.PreSptModLoader` →
    `OnLoadOrder.Preload`. All modified settings fields
    (`Sell.Chance.Base`/`MinSellChancePercent`/`MaxSellChancePercent`, `Sell.Time.Min/Max`,
    `Sell.Fees`, `RunIntervalSeconds`, `RunIntervalValues.OutOfRaid`) were checked
    against 4.1 server code and remain unchanged

  - `ShowMeTheMoneyMod` — Entry point changed from `IPreSptLoadModAsync.PreSptLoadAsync()` →
    `IOnLoad.OnLoadAsync(CancellationToken)`. Service calls stay unchanged

  - Build configuration — Adopted upstream's `SptRoot`/`SptManaged`/`SptBepInEx`/`SptRuntime`
    layout and `Directory.Build.targets` validation, retaining this fork's `Version` declaration
    (2.7.0) and automatic installation copying. Added `E:\SPT 4.1` as the default so
    fresh clones build without `Directory.Build.props.user`

  - `.gitmodules` — Upstream switched to a relative URL that fails in forks (see build section).
    Kept the absolute URL

- Kept the `PluginContextDataHolder` compatibility shim. This repository's Quick Sell
  is also moving to 4.1, but some users still use distributed Quick Sell 2.3.0;
  retaining the no-cost shim supports them.

- **Fixed the server mod not being installed after builds.** The client project had a copy
  target, but **the server project did not** (neither did upstream — it only exported to
  `Publish`, requiring a separate `dotnet publish`). Builds installed only the client,
  which immediately called `/showMeTheMoney/getFleaPrices` and
  `/showMeTheMoney/getPartialRagfairConfig` without server handlers.
  Logs showed only `[Error] 처리되지 않은 응답` (unhandled response), confirmed in
  26/09/07 server logs: `com.swiftxp.spt.showmethemoney` absent from 45 loaded mods. Added
  `CopyToSPT` using the release-layout folder name (`user/mods/com.swiftxp.spt.showmethemoney`)

- Aligned divergent client/server versions: upstream's 4.1 port hardcoded
  `2.8.0` in the server project, overriding the shared `2.7.0` default. Raised the shared default to `2.8.0`
  so both match again (Quick Sell requires `2.6.0` or later, so either version satisfies it)

