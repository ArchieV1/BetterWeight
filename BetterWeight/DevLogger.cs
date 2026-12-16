using HarmonyLib;
using Verse;

namespace ArchieVBetterWeight;

internal static class DevLogger
{
    /// <summary>
    /// Logs message if DevMode is on
    /// </summary>
    /// <param name="message">The message to log.</param>
    public static void DevMessage(object message)
    {
        if (BetterWeight.DevMode is not false)
        {
            Log.Message(Format(message));
        }
    }

    public static void DevMessage(params object[] messages)
    {
        DevMessage(messages.Join());
    }

    /// <summary>
    /// Logs warning if DevMode is on
    /// </summary>
    /// <param name="message">The message to log.</param>
    public static void DevWarning(object message)
    {
        if (BetterWeight.DevMode is not false)
        {
            Log.Warning(Format(message));
        }
    }
    
    public static void DevWarning(params object[] messages)
    {
        DevWarning(messages.Join());
    }

    /// <summary>
    /// Logs error if DevMode is on
    /// </summary>
    /// <param name="message">The message to log.</param>
    public static void DevError(object message)
    {
        if (BetterWeight.DevMode is not false)
        {
            Log.Error(Format(message));
        }
    }
    
    public static void DevError(params object[] messages)
    {
        DevError(messages.Join());
    }

    private static string Format(object message)
    {
        return $"BetterWeight: {message}";
    }
}