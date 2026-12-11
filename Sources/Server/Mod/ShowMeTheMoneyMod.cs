using System.Threading;
using System.Threading.Tasks;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SwiftXP.SPT.ShowMeTheMoney.Server.Services;

namespace SwiftXP.SPT.ShowMeTheMoney.Server;

[Injectable(InjectionType = InjectionType.Singleton, TypePriority = OnLoadOrder.Preload + 1)]

public class ShowMeTheMoneyMod(InstantFleaSellService instantFleaSellService)
    : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        instantFleaSellService.Apply();

        return Task.CompletedTask;
    }
}
