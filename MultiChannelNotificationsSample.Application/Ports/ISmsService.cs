namespace MultiChannelNotificationsSample.Application.Ports;

/// <summary>
/// Порт для SMS сервісу
/// </summary>
public interface ISmsService
{
    /// <summary>
    /// Відправляє SMS повідомлення
    /// </summary>
    /// <param name="phoneNumber">Номер телефону одержувача</param>
    /// <param name="message">Текст повідомлення</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>True, якщо SMS успішно відправлено</returns>
    Task<bool> SendSmsAsync(string phoneNumber, string message, CancellationToken cancellationToken = default);
}
