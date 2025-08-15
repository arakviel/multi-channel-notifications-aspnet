using MediatR;

namespace MultiChannelNotificationsSample.Application.Common;

/// <summary>
/// Базовий інтерфейс для всіх команд (Command) в CQRS
/// </summary>
public interface ICommand : IRequest
{
}

/// <summary>
/// Базовий інтерфейс для всіх команд (Command) з результатом в CQRS
/// </summary>
/// <typeparam name="TResponse">Тип відповіді команди</typeparam>
public interface ICommand<out TResponse> : IRequest<TResponse>
{
}
