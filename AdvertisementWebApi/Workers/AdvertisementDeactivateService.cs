// using AdvertisementWebApi.Data;
// using Microsoft.EntityFrameworkCore;
//
// public class AdvertisementDeactivateService : BackgroundService
// {
//     private readonly IServiceScopeFactory _scopeFactory;
//     private readonly ILogger<AdvertisementDeactivateService> _logger;
//
//     public AdvertisementDeactivateService(
//         IServiceScopeFactory scopeFactory,
//         ILogger<AdvertisementDeactivateService> logger)
//     {
//         _scopeFactory = scopeFactory;
//         _logger = logger;
//     }
//
//     protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//     {
//         while (!stoppingToken.IsCancellationRequested)
//         {
//             using var scope = _scopeFactory.CreateScope();
//             var db = scope.ServiceProvider
//                 .GetRequiredService<ApplicationDbContext>();
//
//             var expiredAds = await db.Advertisements
//                 .Where(a => a.IsActive && a.ExpireAt < DateTime.UtcNow)
//                 .ToListAsync(stoppingToken);
//
//             foreach (var ad in expiredAds)
//                 ad.IsActive = false;
//
//             if (expiredAds.Any())
//             {
//                 await db.SaveChangesAsync(stoppingToken);
//                 _logger.LogInformation(
//                     $"Деактивировано {expiredAds.Count} объявлений");
//             }
//
//             await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
//         }
//     }