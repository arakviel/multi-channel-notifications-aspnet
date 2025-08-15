namespace MultiChannelNotificationsSample.Application.Common;

/// <summary>
/// Представляє результат операції без значення
/// </summary>
public class Result
{
    /// <summary>
    /// Чи була операція успішною
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Чи була операція невдалою
    /// </summary>
    public bool IsFailure => !IsSuccess;

    /// <summary>
    /// Повідомлення про помилку
    /// </summary>
    public string Error { get; }

    protected Result(bool isSuccess, string error)
    {
        if (isSuccess && !string.IsNullOrEmpty(error))
            throw new InvalidOperationException("Успішний результат не може мати повідомлення про помилку");

        if (!isSuccess && string.IsNullOrEmpty(error))
            throw new InvalidOperationException("Невдалий результат повинен мати повідомлення про помилку");

        IsSuccess = isSuccess;
        Error = error;
    }

    /// <summary>
    /// Створює успішний результат
    /// </summary>
    /// <returns>Успішний результат</returns>
    public static Result Success() => new(true, string.Empty);

    /// <summary>
    /// Створює невдалий результат
    /// </summary>
    /// <param name="error">Повідомлення про помилку</param>
    /// <returns>Невдалий результат</returns>
    public static Result Failure(string error) => new(false, error);

    /// <summary>
    /// Створює успішний результат зі значенням
    /// </summary>
    /// <typeparam name="T">Тип значення</typeparam>
    /// <param name="value">Значення</param>
    /// <returns>Успішний результат зі значенням</returns>
    public static Result<T> Success<T>(T value) => new(value, true, string.Empty);

    /// <summary>
    /// Створює невдалий результат зі значенням
    /// </summary>
    /// <typeparam name="T">Тип значення</typeparam>
    /// <param name="error">Повідомлення про помилку</param>
    /// <returns>Невдалий результат</returns>
    public static Result<T> Failure<T>(string error) => new(default, false, error);
}

/// <summary>
/// Представляє результат операції зі значенням
/// </summary>
/// <typeparam name="T">Тип значення</typeparam>
public class Result<T> : Result
{
    /// <summary>
    /// Значення результату
    /// </summary>
    public T Value { get; }

    protected internal Result(T? value, bool isSuccess, string error) : base(isSuccess, error)
    {
        Value = value!;
    }
}
