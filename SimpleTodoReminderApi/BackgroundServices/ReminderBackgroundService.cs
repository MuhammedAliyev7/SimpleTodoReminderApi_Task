using Microsoft.EntityFrameworkCore;
using SimpleTodoReminderApi.Data;
using SimpleTodoReminderApi.Services;

namespace SimpleTodoReminderApi.BackgroundServices;

public class ReminderBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ReminderBackgroundService> _logger;

    public ReminderBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<ReminderBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("ReminderBackgroundService started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                var now = DateTime.UtcNow;
                var oneDayLater = now.AddDays(1);

                var items = await db.ToDoItems
                    .Where(x => !x.ReminderSent &&
                                x.ExpireDate > now &&
                                x.ExpireDate <= oneDayLater)
                    .ToListAsync(stoppingToken);

                foreach (var item in items)
                {
                    await emailService.SendEmailAsync(
                        item.UserEmail,
                        "Todo Reminder",
                        $"'{item.Title}' item-in bitme vaxtina 1 gunden az qalib. ExpireDate: {item.ExpireDate:u}");

                    item.ReminderSent = true;
                }

                if (items.Count > 0)
                {
                    await db.SaveChangesAsync(stoppingToken);
                    _logger.LogInformation("{Count} item ucun reminder gonderildi", items.Count);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Background service xetasi");
            }

            await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
        }
    }
}