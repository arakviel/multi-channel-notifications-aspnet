namespace MultiChannelNotificationsSample.Application.Ports;

/// <summary>
/// Порт для сервісу електронної пошти
/// </summary>
public interface IEmailService
{
    /// <summary>
    /// Відправляє email повідомлення
    /// </summary>
    /// <param name="to">Адреса одержувача</param>
    /// <param name="subject">Тема повідомлення</param>
    /// <param name="body">Тіло повідомлення</param>
    /// <param name="cancellationToken">Токен скасування</param>
    /// <returns>True, якщо email успішно відправлено</returns>
    Task<bool> SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default);
}
