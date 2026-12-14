using VitalO.Context;
using VitalO.Interface.IService;

namespace VitalO;

public class TaxServices : BackgroundService
{
    IServiceScopeFactory _serviceScopeFactory;
    public TaxServices(IServiceScopeFactory serviceScopeFactory)
    {
        _serviceScopeFactory = serviceScopeFactory;
    }
    protected async override Task ExecuteAsync(CancellationToken token)
    {
        using var vscope = _serviceScopeFactory.CreateScope();
        var tokenContext = vscope.ServiceProvider.GetRequiredService<ITaxService>();
        await tokenContext.FileTaxes();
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
public class PaySlipServices : BackgroundService
{
    IServiceScopeFactory _serviceScopeFactory;
    public PaySlipServices(IServiceScopeFactory serviceScopeFactory)
    {
        _serviceScopeFactory = serviceScopeFactory;
    }
    protected async override Task ExecuteAsync(CancellationToken token)
    {
        using var vscope = _serviceScopeFactory.CreateScope();
        var tokenContext = vscope.ServiceProvider.GetRequiredService<IPaySlipService>();
        await tokenContext.CreatePaySlips();
        await Task.Delay(DateTime.UtcNow.Month);
        await Task.CompletedTask;
    }
}
public class RevenueServices : BackgroundService
{
    IServiceScopeFactory _serviceScopeFactory;
    public RevenueServices(IServiceScopeFactory serviceScopeFactory)
    {
        _serviceScopeFactory = serviceScopeFactory;
    }
    protected async override Task ExecuteAsync(CancellationToken token)
    {
        using var vscope = _serviceScopeFactory.CreateScope();
        var tokenContext = vscope.ServiceProvider.GetRequiredService<IRevenueService>();
        await tokenContext.CreateRevenue();
        await Task.Delay(DateTime.UtcNow.Month);
        await Task.CompletedTask;
    }
}