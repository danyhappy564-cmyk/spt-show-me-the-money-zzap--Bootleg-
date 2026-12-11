using System;
using System.Text.Json;
using System.Threading.Tasks;
using SPTushonka.Common.Http;
using SwiftXP.SPT.Common.Loggers;
using SwiftXP.SPT.ShowMeTheMoney.Client.Data;
using SwiftXP.SPT.ShowMeTheMoney.Client.Data.Holders;

namespace SwiftXP.SPT.ShowMeTheMoney.Client.Services;

public class PartialRagfairConfigService(ISimpleSptLogger simpleSptLogger)
{
    // The server writes camelCase names.
    private static readonly JsonSerializerOptions s_jsonOptions = new(JsonSerializerDefaults.Web);

    public async Task GetPartialRagfairConfigAsync()
    {
        try
        {
            string jsonResult = await RequestHandler.GetJsonAsync(Constants.RemotePathToGetPartialRagfairConfig);
            PartialRagfairConfig? partialRagfairConfig = JsonSerializer.Deserialize<PartialRagfairConfig>(jsonResult, s_jsonOptions);

            if (partialRagfairConfig != null)
                PartialRagfairConfigHolder.UpdateData(partialRagfairConfig);
        }
        catch (Exception ex)
        {
            simpleSptLogger.LogException(ex);
        }
    }
}
