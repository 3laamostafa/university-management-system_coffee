namespace Applications.Interfaces.Logger;

public interface IAppLogger
{
    void LogError(string message, Exception? ex = null, object? value = null);
    void LogInformation(string message, object? value = null);
    void LogWarning(string message, object? value = null);
}
