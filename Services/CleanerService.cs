using LnkMaker.Context;
using Microsoft.EntityFrameworkCore;

namespace LnkMaker.Services
{
    public class CleanerService : BackgroundService
    {
        private static readonly TimeSpan Interval = TimeSpan.FromHours(24);

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<CleanerService> _logger;

        public CleanerService(IServiceScopeFactory scopeFactory, ILogger<CleanerService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var removed = await Sweep(stoppingToken);
                    _logger.LogInformation("Cleaner removed {Count} expired links", removed);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Cleaner sweep failed");
                }

                await Task.Delay(Interval, stoppingToken);
            }
        }

        private async Task<int> Sweep(CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ShortContext>();

            var now = DateTime.UtcNow;
            return await db.Shorts.Where(lnk => now > lnk.Expire).ExecuteDeleteAsync(ct);
            
        }
    }
}
