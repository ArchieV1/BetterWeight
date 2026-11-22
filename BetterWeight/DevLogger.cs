using Verse;

namespace ArchieVBetterWeight
{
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
                Log.Message(message.ToString());
            }
        }

        /// <summary>
        /// Logs warning if DevMode is on
        /// </summary>
        /// <param name="message">The message to log.</param>
        public static void DevWarning(object message)
        {
            if (BetterWeight.DevMode is not false)
            {
                Log.Warning(message.ToString());
            }
        }

        /// <summary>
        /// Logs error if DevMode is on
        /// </summary>
        /// <param name="message">The message to log.</param>
        public static void DevError(object message)
        {
            if (BetterWeight.DevMode is not false)
            {
                Log.Error(message.ToString());
            }
        }
    }
}
