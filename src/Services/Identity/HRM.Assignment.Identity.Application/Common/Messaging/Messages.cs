using HRM.Assignment.BuildingBlocks.Domain.Results;
using MediatR;

namespace HRM.Assignment.Identity.Application.Common.Messaging;

/// <summary>A command that produces no value, only success/failure.</summary>
public interface ICommand : IRequest<Result>;

/// <summary>A command that returns <typeparamref name="TResponse"/> on success.</summary>
public interface ICommand<TResponse> : IRequest<Result<TResponse>>;

/// <summary>A read-only query returning <typeparamref name="TResponse"/>.</summary>
public interface IQuery<TResponse> : IRequest<Result<TResponse>>;

public interface ICommandHandler<in TCommand> : IRequestHandler<TCommand, Result>
    where TCommand : ICommand;

public interface ICommandHandler<in TCommand, TResponse> : IRequestHandler<TCommand, Result<TResponse>>
    where TCommand : ICommand<TResponse>;

public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>;
