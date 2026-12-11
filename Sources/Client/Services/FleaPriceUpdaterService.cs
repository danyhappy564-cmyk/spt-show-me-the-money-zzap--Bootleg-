using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using SPTushonka.Common.Http;
using SwiftXP.SPT.Common.ConfigurationManager;
using SwiftXP.SPT.Common.EFT;
using SwiftXP.SPT.Common.Loggers;
using SwiftXP.SPT.ShowMeTheMoney.Client.Contexts.Holders;
using SwiftXP.SPT.ShowMeTheMoney.Client.Data.Holders;
using UnityEngine;

namespace SwiftXP.SPT.ShowMeTheMoney.Client.Services;

public class FleaPriceUpdaterService(ISimpleSptLogger simpleSptLogger)
{
    private const float CheckIntervalSeconds = 30f;

    private float _nextCheck;

    private volatile bool _forceUpdate;

    private volatile bool _isRunning;

    /// <summary>
    /// Called once per frame. Whether an update is due depends on game state, which may only be read on the
    /// game's own thread; the download and the parsing run in the background.
    /// </summary>
    public void Update()
    {
        if (_isRunning || (!_forceUpdate && Time.realtimeSinceStartup < _nextCheck))
            return;

        _nextCheck = Time.realtimeSinceStartup + CheckIntervalSeconds;

        if (!_forceUpdate && !IsUpdateDue())
            return;

        _forceUpdate = false;
        _isRunning = true;
        _ = Task.Run(DownloadFleaPricesAsync);
    }

    public void ForceUpdate()
    {
        _forceUpdate = true;
    }

    private static bool IsUpdateDue()
    {
        if (EFTHelper.IsInRaid && !PluginContextHolder.Current!.Configuration!.UpdateDuringRaid.IsEnabled())
            return false;

        return FleaPriceDataHolder.Current == null
            || (DateTime.UtcNow - FleaPriceDataHolder.Current.Timestamp).TotalMinutes
                >= PluginContextHolder.Current!.Configuration!.UpdateInterval.GetValue();
    }

    private async Task DownloadFleaPricesAsync()
    {
        try
        {
            byte[] json = await RequestHandler.HttpClient.GetAsync(Constants.RemotePathToGetFleaPrices);
            Dictionary<string, double>? fleaPrices = JsonSerializer.Deserialize<Dictionary<string, double>>(json);

            if (fleaPrices != null)
                FleaPriceDataHolder.UpdateData(fleaPrices);
        }
        catch (Exception ex)
        {
            simpleSptLogger.LogException(ex);
        }
        finally
        {
            _isRunning = false;
        }
    }
}
