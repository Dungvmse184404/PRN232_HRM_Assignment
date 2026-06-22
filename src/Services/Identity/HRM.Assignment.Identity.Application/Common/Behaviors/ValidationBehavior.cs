using FluentValidation;
using MediatR;
using ValidationException = HRM.Assignment.Identity.Application.Common.Exceptions.ValidationException;

namespace HRM.Assignment.Identity.Application.Common.Behaviors;

/// <summary>
/// MediatR pipeline step that runs every FluentValidation validator
/// registered for a request before its handler executes.
/// </summary>
public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);
        var failures = (await Task.WhenAll(
                validators.Select(v => v.ValidateAsync(context, cancellationToken))))
            .SelectMany(result => result.Errors)
            .Where(failure => failure is not null)
            .Select(failure => failure.ErrorMessage)
            .Distinct()
            .ToArray();

        if (failures.Length != 0)
            throw new ValidationException(failures);

        return await next();
    }
}
