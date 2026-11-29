namespace Inventory.Domain.Interfaces;

/// <summary>
/// Simple logging contract used across Application, Infrastructure, and Web layers.
/// </summary>
public interface IAppLogger
{
    void LogInfo(string message);
    void LogWarning(string message);
    void LogError(string message, Exception? ex = null);
}
