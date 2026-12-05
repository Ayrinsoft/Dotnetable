using Dotnetable.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Dotnetable.Infrastructure.Services;

/// <summary>
/// Publishes posts whose status is scheduled and whose scheduled time has passed.
/// Public reads also treat a due schedule as visible, so a late tick does not hide the post.
/// </summary>
public sealed class PostPublishService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IDatabaseConfigStore _configStore;
    private readonly ILogger<PostPublishService> _logger;

    public PostPublishService(
        IServiceScopeFactory scopeFactory,
        IDatabaseConfigStore configStore,
        ILogger<PostPublishService> logger)
    {
        _scopeFactory = scopeFactory;
        _configStore = configStore;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(Interval, stoppingToken);
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                if (_configStore.IsConfigured)
                {
                    using var scope = _scopeFactory.CreateScope();
                    var published = await scope.ServiceProvider.GetRequiredService<IPostService>()
                        .PublishDueAsync(stoppingToken);
                    if (published > 0)
                        _logger.LogInformation("Published {Count} scheduled post(s).", published);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Scheduled post publish failed");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }
}
