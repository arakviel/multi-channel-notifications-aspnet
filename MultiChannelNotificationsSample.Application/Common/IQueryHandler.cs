using MediatR;

namespace MultiChannelNotificationsSample.Application.Common;

/// <summary>
/// Базовий інтерфейс для всіх обробників запитів (Query Handler) в CQRS
/// </summary>
/// <typeparam name="TQuery">Тип запиту</typeparam>
/// <typeparam name="TResponse">Тип відповіді</typeparam>
public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
}
