using System;
using Verse;

namespace ArchieVBetterWeight
{
    /// <summary>
    /// Exists just to use this constructor annotation.
    /// </summary>
    [StaticConstructorOnStartup]
    public static class BetterWeightStaticInitialiser
    {
        static BetterWeightStaticInitialiser()
        {
            if (BetterWeight.Instance == null) return;
            
            try
            {
                Log.Message($"{DateTime.Now:HH:mm:ss tt} Loading BetterWeight...");
                BetterWeight.SetDefaultSettingsIfNeeded(BetterWeight.Instance.Settings);
                BetterWeight.LoadOldSettingsValues(BetterWeight.Instance.Settings);
                BetterWeight.CalculateAllMasses(BetterWeight.Instance.Settings, true);
                Log.Message($"{DateTime.Now:HH:mm:ss tt} Finished loading BetterWeight");
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
                Log.Error("Failed to load BetterWeight.");
                Log.Error("Please leave a bug report at https://github.com/ArchieV1/BetterWeight or the Steam Workshop page");
            }
        }
    }
}