using System.Threading.Tasks;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using SwiftXP.SPT.Common.Loggers;
using SwiftXP.SPT.ShowMeTheMoney.Client.Configuration;
using SwiftXP.SPT.ShowMeTheMoney.Client.Contexts.Holders;
using SwiftXP.SPT.ShowMeTheMoney.Client.Patches;
using SwiftXP.SPT.ShowMeTheMoney.Client.Services;

namespace SwiftXP.SPT.ShowMeTheMoney.Client;

[BepInPlugin("com.swiftxp.spt.showmethemoney", MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInDependency("com.sptushonka.custom")]
[BepInDependency("com.fika.headless", BepInDependency.DependencyFlags.SoftDependency)]
[BepInProcess("EscapeFromTarkov.exe")]
public class Plugin : BasePlugin
{
    private FleaPriceUpdaterService? _fleaPriceUpdaterService;

    public override void Load()
    {
        // Todo: Check if mod is running under fika headless.

        SimpleSptLogger simpleSptLogger = new(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_VERSION);
        PluginConfiguration pluginConfiguration = new(Config, () => _fleaPriceUpdaterService?.ForceUpdate());

        PluginContextHolder.SetContextInstances(simpleSptLogger, pluginConfiguration);

        PartialRagfairConfigService partialRagfairConfigService = new(simpleSptLogger);
        _ = Task.Run(partialRagfairConfigService.GetPartialRagfairConfigAsync);

        _fleaPriceUpdaterService = new FleaPriceUpdaterService(simpleSptLogger);

        EnablePatches();

        PluginRunner.Start(this, update: () =>
        {
            _fleaPriceUpdaterService.Update();
            FleaTaxToggleService.Update();
        });
    }

    private static void EnablePatches()
    {
        new TraderClassPatch().Enable();

        new EditBuildScreenShowPatch().Enable();
        new EditBuildScreenClosePatch().Enable();

        new GridItemOnPointerEnterPatch().Enable();
        new GridItemOnPointerExitPatch().Enable();

        new InventoryScreenClosePatch().Enable();

        new SimpleTooltipShowPatch().Enable();
    }
}
