using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace BankCardService.API.Extensions;

public static class RateLimitingExtensions
{
    public static IServiceCollection AddRateLimitingConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddRateLimiter(options =>
        {
            options.AddFixedWindowLimiter("fixed", limiterOptions =>
            {
                limiterOptions.PermitLimit = 5;                  // 5 ????????
                limiterOptions.Window = TimeSpan.FromSeconds(10); // ?? 10 ??????
                limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                limiterOptions.QueueLimit = 0; // ??? ???????, ????? 429
            });
        });

        return services;
    }
}
