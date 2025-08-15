using MediatR;

namespace MultiChannelNotificationsSample.Application.Common;

/// <summary>
/// Базовий інтерфейс для всіх обробників команд (Command Handler) в CQRS
/// </summary>
/// <typeparam name="TCommand">Тип команди</typeparam>
public interface ICommandHandler<in TCommand> : IRequestHandler<TCommand>
    where TCommand : ICommand
{
}

/// <summary>
/// Базовий інтерфейс для всіх обробників команд (Command Handler) з результатом в CQRS
/// </summary>
/// <typeparam name="TCommand">Тип команди</typeparam>
/// <typeparam name="TResponse">Тип відповіді</typeparam>
public interface ICommandHandler<in TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
}
