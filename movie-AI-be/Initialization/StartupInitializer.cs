

using movie_AI_BE.Persistence;

namespace movie_AI_be.Extensions;

public class StartupInitializer: IHostedService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<StartupInitializer> _logger;

    public StartupInitializer(IServiceScopeFactory scopeFactory, ILogger<StartupInitializer> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        await CheckDatabaseAsync(cancellationToken);
        // await CheckSmtpAsync();
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private async Task CheckDatabaseAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Checking database connection...");

        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            if (await dbContext.Database.CanConnectAsync(cancellationToken))
            {
                _logger.LogInformation("Database connection successful.");
            }
            else
            {
                _logger.LogError("Database connection failed.");
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Database connection failed.");
        }
    }

    // private async Task CheckSmtpAsync()
    // {
    //     _logger.LogInformation("Checking SMTP connection...");
    //     try
    //     {
    //         await _smtpValidator.ValidateAsync();
    //         _logger.LogInformation("SMTP connection successful.");
    //     }
    //     catch (Exception exception)
    //     {
    //         _logger.LogWarning(exception, "SMTP connection failed.");
    //     }
    // }
}