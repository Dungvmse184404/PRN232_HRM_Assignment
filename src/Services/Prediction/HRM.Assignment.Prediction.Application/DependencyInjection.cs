using Microsoft.Extensions.DependencyInjection;

namespace HRM.Assignment.Prediction.Application;

/// <summary>
/// Composition root for the Application layer of the Prediction service.
/// (MediatR/validators are added when the CQRS layer is built.)
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services) => services;
}
