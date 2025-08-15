using System.Reflection;

namespace MultiChannelNotificationsSample.Application;

/// <summary>
/// Клас для отримання посилання на збірку Application
/// </summary>
public static class AssemblyReference
{
    /// <summary>
    /// Збірка Application
    /// </summary>
    public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}
