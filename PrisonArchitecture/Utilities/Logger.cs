using NLog;

namespace PrisonArchitecture.Utilities;

public static class Logger
{
    private static readonly ILogger Instance = LogManager.GetCurrentClassLogger();

    public static void Debug(string message)
    {
        Instance.Debug(message);
    }

    public static void Info(string message)
    {
        Instance.Info(message);
    }

    public static void Warning(string message)
    {
        Instance.Warn(message);
    }

    public static void Error(string message, Exception ex = null)
    {
        if (ex != null)
            Instance.Error(ex, message);
        else
            Instance.Error(message);
    }

    public static void Fatal(string message, Exception ex = null)
    {
        if (ex != null)
            Instance.Fatal(ex, message);
        else
            Instance.Fatal(message);
    } 
}