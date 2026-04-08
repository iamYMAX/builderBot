using ConstructionBot.Domain.Interfaces;
using ConstructionBot.Infrastructure.Persistence;
using ConstructionBot.Infrastructure.Persistence.Repositories;
using ConstructionBot.Infrastructure.Services;
using ConstructionBot.Infrastructure.Telegram;
using ConstructionBot.Infrastructure.Telegram.Handlers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot;

namespace ConstructionBot.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IWorkerRepository, WorkerRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<IPhotoStorageService, LocalPhotoStorageService>();

        services.AddMemoryCache();
        services.AddScoped<UpdateHandler>();

        var botToken = configuration["TelegramBot:Token"];
        if (!string.IsNullOrEmpty(botToken))
        {
            services.AddSingleton<ITelegramBotClient>(new TelegramBotClient(botToken));
            services.AddHostedService<TelegramBotBackgroundService>();
        }

        return services;
    }
}
