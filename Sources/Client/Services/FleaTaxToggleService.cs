using SwiftXP.SPT.Common.ConfigurationManager;
using SwiftXP.SPT.ShowMeTheMoney.Client.Contexts.Holders;
using SwiftXP.SPT.ShowMeTheMoney.Client.Patches;

namespace SwiftXP.SPT.ShowMeTheMoney.Client.Services;

/// <summary>Redraws an open price tooltip when the flea tax key is pressed or released.</summary>
public static class FleaTaxToggleService
{
    private static bool s_fleaTaxIsToggled;

    /// <summary>Called once per frame.</summary>
    public static void Update()
    {
        if (!SimpleTooltipShowPatch.PatchIsActive
            || !PluginContextHolder.Current!.Configuration!.FleaTaxToggleMode.IsEnabled())
        {
            s_fleaTaxIsToggled = false;
            return;
        }

        bool isPressed = PluginContextHolder.Current!.Configuration!.FleaTaxToggleKey.GetValue().IsPressed();
        if (isPressed == s_fleaTaxIsToggled)
            return;

        s_fleaTaxIsToggled = isPressed;
        SimpleTooltipShowPatch.Update();
    }
}
