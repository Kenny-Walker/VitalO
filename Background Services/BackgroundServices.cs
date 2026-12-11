using VitalO.Context;
using VitalO.Interface.IService;

namespace VitalO;

public class BackgroundServices : BackgroundService
{
    IServiceScopeFactory _serviceScopeFactory;
    ITaxService _taxService;
    public BackgroundServices(IServiceScopeFactory serviceScopeFactory)
    {
        _serviceScopeFactory = serviceScopeFactory;
    }
    protected async override Task ExecuteAsync(CancellationToken token)
    {
        using var vscope = _serviceScopeFactory.CreateScope();
        var context = vscope.ServiceProvider.GetRequiredService<VitalOContext>();
        await Task.CompletedTask;
    }
    protected async Task CheckTokenAsync()
    {
        using var vscope = _serviceScopeFactory.CreateScope();
        var tokenContext = vscope.ServiceProvider.GetRequiredService<ITokenService>();
        await tokenContext.CheckToken();
        await Task.Delay(1800000);
        await Task.CompletedTask;
    }

}
public class TokenServices : BackgroundService
{
    IServiceScopeFactory _serviceScopeFactory;
    public TokenServices(IServiceScopeFactory serviceScopeFactory)
    {
        _serviceScopeFactory = serviceScopeFactory;
    }
    protected async override Task ExecuteAsync(CancellationToken token)
    {
        using var vscope = _serviceScopeFactory.CreateScope();
        var tokenContext = vscope.ServiceProvider.GetRequiredService<ITokenService>();
        await tokenContext.CheckToken();
        await Task.Delay(1800000);
        await Task.CompletedTask;
    }
}