using System;
using Verse;
using static ArchieVBetterWeight.DevLogger;

namespace ArchieVBetterWeight
{
    /// <summary>
    /// Exists just to use this constructor annotation.
    /// </summary>
    [StaticConstructorOnStartup]
    class BetterWeightInitialiser
    {
        static BetterWeightInitialiser()
        {
            DevWarning("StaticClass");
            LogAllBuildings();

            BetterWeight.SetDefaultSettingsIfNeeded();

            try
            {
                DevMessage($"{DateTime.Now:HH:mm:ss tt} Loading BetterWeight...");
                BetterWeight.LoadOldSettingsValues();
                BetterWeight.CalculateAllMasses(true);
                DevMessage($"{DateTime.Now:HH:mm:ss tt} Finished loading BetterWeight");
            }
            catch (Exception e)
            {
                DevError(e.ToString());
                DevError("Failed to load BetterWeight.");
                DevError("Please leave a bug report at https://github.com/ArchieV1/BetterWeight or the steam workshop page");
            }
        }

        /// <summary>
        /// Log all buildings.
        /// </summary>
        private static void LogAllBuildings()
        {
            for (var i = 0; i < DefDatabase<ThingDef>.AllDefsListForReading.Count; i++)
            {
                ThingDef thing = DefDatabase<ThingDef>.AllDefsListForReading[i];
                if (thing.category == ThingCategory.Building && !thing.defName.Contains("Frame"))
                {
                    DevMessage(thing.defName);
                }
            }
        }
    }
}