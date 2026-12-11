using BepInEx.Unity.IL2CPP;
using Comfort.Common;
using EFT;
using SPTushonka.Reflection.Utils;

namespace SwiftXP.SPT.Common.EFT;

public static class EFTGameExtensions
{
    public static bool IsFikaHeadlessInstalled()
    {
        return IL2CPPChainloader.Instance.Plugins.ContainsKey("com.fika.headless");
    }

    public static bool IsInRaid
    {
        get
        {
            AbstractGame? game = Singleton<AbstractGame>.Instance;

            return game != null && game.InRaid;
        }
    }

    // The app hands the session out as an interface wrapper, so ask the game object itself for its class.
    public static EftClientBackendSession Session =>
        Il2.As<EftClientBackendSession>(ClientAppUtils.GetClientApp().GetClientBackEndSession());
}

public static class EFTHelper
{
    public static bool IsInRaid => EFTGameExtensions.IsInRaid;
}
