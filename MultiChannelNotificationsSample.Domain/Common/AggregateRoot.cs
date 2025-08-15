namespace MultiChannelNotificationsSample.Domain.Common;

/// <summary>
/// Базовий клас для агрегатних коренів в домені.
/// Агрегатний корінь є точкою входу для всіх операцій над агрегатом.
/// </summary>
/// <typeparam name="TId">Тип ідентифікатора агрегатного кореня</typeparam>
public abstract class AggregateRoot<TId> : Entity<TId>
    where TId : notnull
{
    protected AggregateRoot(TId id) : base(id)
    {
    }
}
