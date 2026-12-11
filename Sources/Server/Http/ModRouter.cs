using System.Text.Json;
using System.Threading.Tasks;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Utils;
using SwiftXP.SPT.ShowMeTheMoney.Server.Services;

namespace SwiftXP.SPT.ShowMeTheMoney.Server.Http;

/// <summary>
/// The two routes the client plug-in reads. They go through SPT's own router because the client only
/// understands bodies the server has packed itself - a listener writing plain JSON is unreadable to it.
/// </summary>
[Injectable]
public class ModRouter(JsonUtil jsonUtil, FleaPricesService fleaPricesService, RagfairConfigService ragfairConfigService)
    : StaticRouter(jsonUtil,
    [
        new RouteAction<EmptyRequestData>(
            Constants.RoutePrefix + Constants.RouteGetFleaPrices,
            (url, info, sessionId, output, token) => Json(fleaPricesService.Get())),
        new RouteAction<EmptyRequestData>(
            Constants.RoutePrefix + Constants.RouteGetPartialRagfairConfig,
            (url, info, sessionId, output, token) => Json(ragfairConfigService.Get()))
    ])
{
    private static readonly JsonSerializerOptions s_jsonOptions = new(JsonSerializerDefaults.Web);

    private static ValueTask<string> Json<T>(T value) => new(JsonSerializer.Serialize(value, s_jsonOptions));
}
