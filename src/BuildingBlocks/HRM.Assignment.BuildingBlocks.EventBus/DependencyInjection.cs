using HRM.Assignment.BuildingBlocks.EventBus.Abstractions;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace HRM.Assignment.BuildingBlocks.EventBus;

public static class DependencyInjection
{
    /// <param name="configureConsumers">
    /// Callback đăng ký consumer của service nhận (vd x.AddConsumer&lt;...&gt;()).
    /// Service chỉ publish thì truyền null.
    /// </param>
    public static IServiceCollection AddEventBus(
        this IServiceCollection services,
        IConfiguration configuration,
        Action<IBusRegistrationConfigurator>? configureConsumers = null)
    {
        services.Configure<RabbitMqOptions>(configuration.GetSection(RabbitMqOptions.SectionName));

        services.AddMassTransit(x =>
        {
            configureConsumers?.Invoke(x);
            x.SetKebabCaseEndpointNameFormatter();

            x.UsingRabbitMq((context, cfg) =>
            {
                var options = context.GetRequiredService<IOptions<RabbitMqOptions>>().Value;

                cfg.Host(options.Host, options.VirtualHost, h =>
                {
                    h.Username(options.Username);
                    h.Password(options.Password);
                });
                cfg.ConfigureEndpoints(context); // tạo queue cho mỗi consumer
            });
        });

        services.AddScoped<IEventBus, MassTransitEventBus>();
        return services;
    }
}
