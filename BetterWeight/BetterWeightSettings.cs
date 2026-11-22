using System.Collections.Generic;
using Verse;
using System.Linq;

namespace ArchieVBetterWeight
{
    [StaticConstructorOnStartup]
    public class BetterWeightSettings : ModSettings
    {
        /// <summary>
        /// List of Buildings to patch.
        /// </summary>
        public List<ThingDef> ToPatch { get; set; } = [];

        /// <summary>
        /// List of Buildings not to patch.
        /// </summary>
        public List<ThingDef> NotToPatch { get; set; } = [];

        // Cannot be Properties as need direct access for writing settings to files
        public bool RoundToNearest5;
        public bool IgnoreStuffMass;
        public int NumberOfDpToRoundTo;
        public float Efficiency;
        public bool DevMode;
        
        // Default settings values
        private static float EfficiencyDefault => 65f;
        private static int NumberOfDpToRoundToDefault => 0;
        private static bool IgnoreStuffMassDefault => true;
        private static bool RoundToNearest5Default => true;
        private static bool DevModeDefault => false;

        /// <summary>
        /// List of things to patch by default.
        /// </summary>
        public List<ThingDef> DefaultToPatch { get; set; } = [];

        /// <summary>
        /// List of things not to patch by default.
        /// </summary>
        public List<ThingDef> DefaultNotToPatch { get; set; } = [];

        public bool CalculationMathsSettingsChanged(BetterWeightSettings other)
        {
            return !(
                this.Efficiency.Equals(other.Efficiency) &&
                this.NumberOfDpToRoundTo.Equals(other.NumberOfDpToRoundTo) &&
                this.RoundToNearest5.Equals(other.RoundToNearest5) &&
                this.IgnoreStuffMass.Equals(other.IgnoreStuffMass)
            );
        }

        public void SetMathsValues(float defaultEfficiency, int numberOfDpToRoundTo, bool roundToNearest5, bool ignoreStuffMass)
        {
            this.Efficiency = defaultEfficiency;
            this.NumberOfDpToRoundTo = numberOfDpToRoundTo;
            this.RoundToNearest5 = roundToNearest5;
            this.IgnoreStuffMass = ignoreStuffMass;
        }

        public void SetDefaultMathsValues()
        {
            this.SetMathsValues(EfficiencyDefault,  NumberOfDpToRoundTo, RoundToNearest5, IgnoreStuffMassDefault);
        }
        
        /// <summary>
        /// Make the settings accessible
        /// </summary>
        public override void ExposeData()
        {
            base.ExposeData();

            // Reference settings to val in settings with default values
            Scribe_Values.Look(ref RoundToNearest5, "BetterWeight_roundToNearest5", RoundToNearest5Default);
            Scribe_Values.Look(ref NumberOfDpToRoundTo, "BetterWeight_numberOfDPToRoundTo", NumberOfDpToRoundToDefault);
            // Name has changed but do not want to break old settings pages with 1.7 update
            Scribe_Values.Look(ref Efficiency, "BetterWeight_defaultEfficiency", EfficiencyDefault);
            Scribe_Values.Look(ref IgnoreStuffMass, "BetterWeight_ignoreStuffMass", IgnoreStuffMassDefault);
            Scribe_Values.Look(ref DevMode, "BetterWeight_devMode", DevModeDefault);

            // Do it with ToPatch
            // Create list of strings from ToPatch and if that is blank then create blanks list.
            // Then ref to the settings file
            // Then turn list of strings back into list of ThingDefs by getting the ThingDefs from the DefDatabase using their names
            // The default must be blank as the defs haven't been loaded yet to make a default list
            List<string> toPatchStrings = ToPatch.Select(selector: thing => thing.defName).ToList();
            Scribe_Collections.Look(list: ref toPatchStrings, label: "ToPatch");
            ToPatch = toPatchStrings.Select(selector: DefDatabase<ThingDef>.GetNamedSilentFail).Where(td => td != null).ToList();

            // Same with NotToPatch
            // The default must be blank as the defs haven't been loaded yet to make a default list
            List<string> notToPatchStrings = NotToPatch.Select(selector: td => td.defName).ToList();
            Scribe_Collections.Look(list: ref notToPatchStrings, label: "NotToPatch");
            NotToPatch = notToPatchStrings.Select(selector: DefDatabase<ThingDef>.GetNamedSilentFail).Where(td => td != null).ToList();

            // Same with DefaultToPatch
            // The default must be blank as the defs haven't been loaded yet to make a default list
            List<string> defaultToPatchStrings = DefaultToPatch.Select(selector: td => td.defName).ToList();
            Scribe_Collections.Look(list: ref defaultToPatchStrings, label: "DefaultToPatch");
            DefaultToPatch = defaultToPatchStrings.Select(selector: DefDatabase<ThingDef>.GetNamedSilentFail).Where(td => td != null).ToList();

            // Same with DefaultNotToPatch
            // The default must be blank as the defs haven't been loaded yet to make a default list
            List<string> defaultNotToPatchStrings = DefaultNotToPatch.Select(selector: td => td.defName).ToList();
            Scribe_Collections.Look(list: ref defaultNotToPatchStrings, label: "DefaultNotToPatch");
            DefaultNotToPatch = defaultNotToPatchStrings.Select(selector: DefDatabase<ThingDef>.GetNamedSilentFail).Where(td => td != null).ToList();
        }
    }
}