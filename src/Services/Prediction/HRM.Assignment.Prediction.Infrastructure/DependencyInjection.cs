using HRM.Assignment.BuildingBlocks.Contracts.Grpc.Racing;
using HRM.Assignment.BuildingBlocks.EventBus;
using HRM.Assignment.Prediction.Application.Common.Abstractions;
using HRM.Assignment.Prediction.Application.Common.Ai;
using HRM.Assignment.Prediction.Application.Common.Options;
using HRM.Assignment.Prediction.Infrastructure.Ai;
using HRM.Assignment.Prediction.Infrastructure.Grpc;
using HRM.Assignment.Prediction.Infrastructure.Messaging.Consumers;
using HRM.Assignment.Prediction.Infrastructure.Persistence;
using HRM.Assignment.Prediction.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Assignment.Prediction.Infrastructure;

/// <summary>Composition root for the Infrastructure layer of the Prediction service (EF Core DbContext + repositories).</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<PredictionDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default")));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<PredictionDbContext>());

        services.Configure<WalletOptions>(configuration.GetSection(WalletOptions.SectionName));

        services.AddScoped<IPredictionRepository, PredictionRepository>();
        services.AddScoped<IPredictionQueries, PredictionQueries>();

        services.AddScoped<IPredictionConfigRepository, PredictionConfigRepository>();
        services.AddScoped<IPredictionConfigQueries, PredictionConfigQueries>();

        services.AddScoped<IPredictionRewardRepository, PredictionRewardRepository>();
        services.AddScoped<IPredictionRewardQueries, PredictionRewardQueries>();

        services.AddScoped<IWalletRepository, WalletRepository>();
        services.AddScoped<IWalletQueries, WalletQueries>();

        services.AddScoped<IRaceForecastRepository, RaceForecastRepository>();

        services.AddEventBus(configuration, x =>
        {
            x.AddConsumer<UserRegisteredConsumer>();
        });

        // AI win-probability forecast: relay chain over one or more Ollama backends (feed-direct).
        services.Configure<AiRelayOptions>(configuration.GetSection(AiRelayOptions.SectionName));
        services.Configure<ForecastOptions>(configuration.GetSection(ForecastOptions.SectionName));
        services.AddHttpClient(); // IHttpClientFactory - RelayChatClient builds a client per provider.
        services.AddSingleton<IAiChatTransport, OllamaTransport>();
        services.AddSingleton<IAiChatTransport, OpenAiTransport>(); // Groq / DeepSeek / OpenRouter…
        services.AddScoped<IAiChatClient, RelayChatClient>();

        // Synchronous gRPC call to Racing for the forecast input (race field + season/jockey stats).
        var raceForecastGrpcUrl = configuration["Grpc:RaceForecastDataUrl"] ?? "http://localhost:6002";
        services.AddGrpcClient<RaceForecastData.RaceForecastDataClient>(o => o.Address = new Uri(raceForecastGrpcUrl));
        services.AddScoped<IRaceForecastDataClient, GrpcRaceForecastDataClient>();

        return services;
    }
}
