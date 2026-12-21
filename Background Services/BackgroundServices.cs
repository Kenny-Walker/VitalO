using VitalO.Context;
using VitalO.Interface.IService;

namespace VitalO;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VitalO.Implementations.Service;

public sealed class TaxServices : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<TaxServices> _logger;

    public TaxServices(
        IServiceScopeFactory scopeFactory,
        ILogger<TaxServices> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var nextRunUtc = GetNextYearEndRunUtc(DateTime.UtcNow);
            var delay = nextRunUtc - DateTime.UtcNow;

            if (delay > TimeSpan.Zero)
            {
                await Task.Delay(delay, stoppingToken);
            }

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var taxService = scope.ServiceProvider.GetRequiredService<ITaxService>();
                var response = await taxService.FileTaxes();

                _logger.LogInformation(
                    "Annual Tax Filing Finished. Success: {Success}, Message: {Message}",
                    response.Success,
                    response.Message);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Annual Tax Filing Failed With An Unhandled Exception.");
                await Task.Delay(TimeSpan.FromMinutes(15), stoppingToken);
            }
        }
    }

    private static DateTime GetNextYearEndRunUtc(DateTime utcNow)
    {
        var candidate = new DateTime(utcNow.Year, 12, 31, 23, 55, 0, DateTimeKind.Utc);
        return candidate > utcNow
            ? candidate
            : new DateTime(utcNow.Year + 1, 12, 31, 23, 55, 0, DateTimeKind.Utc);
    }
}
public class TokenServices : BackgroundService
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<TokenServices> _logger;

    public TokenServices(
        IServiceScopeFactory serviceScopeFactory,
        ILogger<TokenServices> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(30));
        await ExecuteCheckAsync(stoppingToken);

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await ExecuteCheckAsync(stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Token Services is stopping due to host shutdown.");
        }
    }

    private async Task ExecuteCheckAsync(CancellationToken stoppingToken)
    {
        try
        {
            using var vscope = _serviceScopeFactory.CreateScope();
            var tokenContext = vscope.ServiceProvider.GetRequiredService<ITokenService>();
            await tokenContext.CheckToken();
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error running CheckToken in TokenServices.");
        }
    }
}
public sealed class MonthlyPayslipService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<MonthlyPayslipService> _logger;

    public MonthlyPayslipService(
        IServiceScopeFactory scopeFactory,
        ILogger<MonthlyPayslipService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var nextRunUtc = GetNext25thRunUtc(DateTime.UtcNow);
            var delay = nextRunUtc - DateTime.UtcNow;

            if (delay > TimeSpan.Zero)
            {
                await Task.Delay(delay, stoppingToken);
            }

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var payslipService = scope.ServiceProvider.GetRequiredService<IPaySlipService>();
                await payslipService.CreatePaySlips();

                _logger.LogInformation("Monthly payslip job completed on the 25th at {RunTimeUtc:u}.", DateTime.UtcNow);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating monthly payslips on the 25th.");
                await Task.Delay(TimeSpan.FromMinutes(15), stoppingToken);
            }
        }
    }

    private static DateTime GetNext25thRunUtc(DateTime utcNow)
    {
        var candidate = new DateTime(utcNow.Year, utcNow.Month, 25, 10, 0, 0, DateTimeKind.Utc);
        if (candidate > utcNow)
        {
            return candidate;
        }

        var nextMonth = utcNow.AddMonths(1);
        return new DateTime(nextMonth.Year, nextMonth.Month, 25, 10, 0, 0, DateTimeKind.Utc);
    }
}
public sealed class QuarterlyRevenueServices : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<QuarterlyRevenueServices> _logger;

    public QuarterlyRevenueServices(
        IServiceScopeFactory scopeFactory,
        ILogger<QuarterlyRevenueServices> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var nextRunUtc = GetNextQuarterStartUtc(DateTime.UtcNow);
            var delay = nextRunUtc - DateTime.UtcNow;

            if (delay > TimeSpan.Zero)
            {
                await Task.Delay(delay, stoppingToken);
            }
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var revenueService = scope.ServiceProvider.GetRequiredService<IRevenueService>();
                var result = await revenueService.CreateRevenue();

                _logger.LogInformation("Quarterly revenue job finished: {Success} - {Message}",
                    result.Success, result.Message);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error running quarterly revenue job");
                //Transient failure doesn't tight-loop
                await Task.Delay(TimeSpan.FromMinutes(15), stoppingToken);
            }
        }
    }

    private static DateTime GetNextQuarterStartUtc(DateTime utcNow)
    {
        int currentQuarterIndex = (utcNow.Month - 1) / 3; // 0=Q1, 1=Q2, 2=Q3, 3=Q4
        int nextQuarterStartMonth = ((currentQuarterIndex + 1) % 4) * 3 + 1;
        int targetYear = nextQuarterStartMonth == 1 ? utcNow.Year + 1 : utcNow.Year;
        var candidate = new DateTime(targetYear, nextQuarterStartMonth, 1, 0, 5, 0, DateTimeKind.Utc);
        if (candidate <= utcNow)
        {
            nextQuarterStartMonth = ((currentQuarterIndex + 2) % 4) * 3 + 1;
            targetYear = nextQuarterStartMonth < utcNow.Month ? utcNow.Year + 1 : utcNow.Year;
            candidate = new DateTime(targetYear, nextQuarterStartMonth, 1, 0, 5, 0, DateTimeKind.Utc);
        }
        return candidate;
    }
}