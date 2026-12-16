using ProjectTaskManagement.Services.Interfaces;

namespace ProjectTaskManagement.API.BackgroundServices;

public class TaskDueNotificationBackgroundService : BackgroundService
{
    private static readonly TimeSpan CheckInterval = TimeSpan.FromMinutes(15);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<TaskDueNotificationBackgroundService> _logger;

    public TaskDueNotificationBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<TaskDueNotificationBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Brief startup delay so migrations and seeding finish first.
        await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);

        await RunCheckSafeAsync(stoppingToken);

        using var timer = new PeriodicTimer(CheckInterval);
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await RunCheckSafeAsync(stoppingToken);
        }
    }

    private async Task RunCheckSafeAsync(CancellationToken stoppingToken)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();
            var created = await notificationService.GenerateDueAndOverdueNotificationsAsync(stoppingToken);

            if (created > 0)
            {
                _logger.LogInformation("Generated {Count} due-date/overdue notifications.", created);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Normal shutdown.
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while generating due-date/overdue task notifications.");
        }
    }
}
