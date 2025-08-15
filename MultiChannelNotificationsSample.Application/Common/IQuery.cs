using MediatR;

namespace MultiChannelNotificationsSample.Application.Common;

/// <summary>
/// Базовий інтерфейс для всіх запитів (Query) в CQRS
/// </summary>
/// <typeparam name="TResponse">Тип відповіді запиту</typeparam>
public interface IQuery<out TResponse> : IRequest<TResponse>
{
}
