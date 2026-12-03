using Applications.Interfaces.Logger;

namespace Infrastructure.Logger;

public class AppLogger : IAppLogger
{
    private readonly string _filePath = Path.Combine(Directory.GetCurrentDirectory(), "Logs.txt");

    public void LogError(string message, Exception? ex = null, object? value = null)
    {
        Log("ERROR", message, ex, value);
    }

    public void LogInformation(string message, object? value = null)
    {
        Log("INFO", message, null, value);
    }

    public void LogWarning(string message, object? value = null)
    {
        Log("WARNING", message, null, value);
    }

    private void Log(string level, string message, Exception? ex = null, object? value = null)
    {
        string date = DateTime.Now.ToString("yyyy/MM/dd - HH:mm:ss");
        string entry = $"- [{date}] [{level}] {message}";

        if (value != null) entry += $" | Value: {value}";
        if (ex != null) entry += $"\n\t - Exception: {ex.Message}";

        File.AppendAllText(_filePath, entry + Environment.NewLine);
    }
}
