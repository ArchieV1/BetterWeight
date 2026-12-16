using System.Collections.Generic;
using Verse;

namespace ArchieVBetterWeight;

public class BetterWeightSettings : ModSettings
{
    /// <summary>
    /// List of Buildings to patch.
    /// </summary>
    public List<string> ToPatch = [];

    /// <summary>
    /// List of Buildings not to patch.
    /// </summary>
    public List<string> NotToPatch = [];

    // Cannot be Properties as need direct access for writing/reading settings to/from files
    public bool RoundToNearest5 = BetterWeightDefaults.RoundToNearest5;
    public bool IgnoreStuffMass = BetterWeightDefaults.IgnoreStuffMass;
    public int NumberOfDpToRoundTo = BetterWeightDefaults.NumberOfDpToRoundTo;
    public float Efficiency = BetterWeightDefaults.Efficiency;
    public bool DevMode = BetterWeightDefaults.DevMode;
    
    /// <summary>
    /// Set ToPatch and NotToPatch to their default lists from the lists that are generated at game start
    /// </summary>
    public void SetListsToDefault()
    {
        this.ToPatch = new (BetterWeightDefaultLists.DefaultToPatch);
        this.NotToPatch = new (BetterWeightDefaultLists.DefaultNotToPatch);
        
        BetterWeight.SortThingDefs(this.ToPatch);
        BetterWeight.SortThingDefs(this.NotToPatch);
    }
    
    public void EnsureInitialised()
    {
        this.ExposeData();
        
        if (this.ToPatch.Count == 0 && this.NotToPatch.Count == 0)
        {
            this.SetListsToDefault();
        }
    }

    private bool CompareMathsSettings(float efficiency, int numberOfDpToRoundTo, bool roundToNearest5,
        bool ignoreStuffMass)
    {
        return !(
            this.Efficiency.Equals(efficiency) &&
            this.NumberOfDpToRoundTo.Equals(numberOfDpToRoundTo) &&
            this.RoundToNearest5.Equals(roundToNearest5) &&
            this.IgnoreStuffMass.Equals(ignoreStuffMass)
        );
    }
    
    public bool CalculationMathsSettingsChanged(BetterWeightSettings other)
    {
        return this.CompareMathsSettings(other.Efficiency, other.NumberOfDpToRoundTo, other.RoundToNearest5, other.IgnoreStuffMass);
    }

    private void SetMathsValues(float defaultEfficiency, int numberOfDpToRoundTo, bool roundToNearest5, bool ignoreStuffMass)
    {
        this.Efficiency = defaultEfficiency;
        this.NumberOfDpToRoundTo = numberOfDpToRoundTo;
        this.RoundToNearest5 = roundToNearest5;
        this.IgnoreStuffMass = ignoreStuffMass;
    }

    public void SetDefaultMathsValues()
    {
        this.SetMathsValues(
            BetterWeightDefaults.Efficiency,
            BetterWeightDefaults.NumberOfDpToRoundTo,
            BetterWeightDefaults.RoundToNearest5,
            BetterWeightDefaults.IgnoreStuffMass);
    }
    
    /// <summary>
    /// Read/Save settings values to/from disk
    /// </summary>
    public override void ExposeData()
    {
        Log.Message($"BetterWeightSettings: Efficiency = {this.Efficiency}");
        // DO NOT REFERENCE `BetterWeightDefaultLists` HERE
        // It will cause a "Chicken-Egg" problem with loading
        
        Scribe_Values.Look(ref this.RoundToNearest5, "BetterWeight_roundToNearest5", BetterWeightDefaults.RoundToNearest5);
        Scribe_Values.Look(ref this.NumberOfDpToRoundTo, "BetterWeight_numberOfDPToRoundTo", BetterWeightDefaults.NumberOfDpToRoundTo);
        Scribe_Values.Look(ref this.Efficiency, "BetterWeight_efficiency", BetterWeightDefaults.Efficiency);
        Scribe_Values.Look(ref this.IgnoreStuffMass, "BetterWeight_ignoreStuffMass", BetterWeightDefaults.IgnoreStuffMass);
        
        Scribe_Values.Look(ref this.DevMode, "BetterWeight_devMode", BetterWeightDefaults.DevMode);
        
        // Lists will never come out as `null`. Always as `[]` if no key
        Scribe_Collections.Look(ref this.ToPatch, "BetterWeight_toPatch");
        Scribe_Collections.Look(ref this.NotToPatch, "BetterWeight_notToPatch");
        
        base.ExposeData();
    }
    
    public override string ToString()
    {
        return $"--BetterWeightSettings--" + 
               $"RoundToNearest5: {this.RoundToNearest5}\n" +
               $"NumberOfDpToRoundTo: {this.NumberOfDpToRoundTo}\n" +
               $"Efficiency: {this.Efficiency}\n" +
               $"IgnoreStuffMass: {this.IgnoreStuffMass}\n" +
               $"DevMode: {this.DevMode}\n" +
               $"--Lists--\n" +
               $"ToPatch: {this.ToPatch.Count}\n" +
               $"NotToPatch: {this.NotToPatch.Count}";
    }
}