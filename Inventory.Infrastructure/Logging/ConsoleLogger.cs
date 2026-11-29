using System.Diagnostics;
using Inventory.Domain.Interfaces;

namespace Inventory.Infrastructure.Logging;

/// <summary>
/// Beginner-friendly console/debug logger implementing the Domain IAppLogger contract.
/// </summary>
public class ConsoleLogger : IAppLogger
{
    public void LogInfo(string message)
    {
        var formatted = $"[INFO] {DateTime.Now:HH:mm:ss} - {message}";
        Console.WriteLine(formatted);
        Debug.WriteLine(formatted);
    }

    public void LogWarning(string message)
    {
        var formatted = $"[WARN] {DateTime.Now:HH:mm:ss} - {message}";
        Console.WriteLine(formatted);
        Debug.WriteLine(formatted);
    }

    public void LogError(string message, Exception? ex = null)
    {
        var formatted = $"[ERROR] {DateTime.Now:HH:mm:ss} - {message}";
        Console.WriteLine(formatted);
        Debug.WriteLine(formatted);

        if (ex != null)
        {
            Debug.WriteLine($"[ERROR] Exception: {ex.Message}");
            Debug.WriteLine($"[ERROR] StackTrace: {ex.StackTrace}");
        }
    }
}
