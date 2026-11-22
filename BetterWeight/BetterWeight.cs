using System;
using System.Collections.Generic;
using Verse;
using UnityEngine;
using HarmonyLib;
using RimWorld;
using static ArchieVBetterWeight.DevLogger;

namespace ArchieVBetterWeight
{
    public partial class BetterWeight : Mod
    {
        private BetterWeightSettings _settings;

        /// <summary>
        /// The instance of the BetterWeight.
        /// </summary>
        public static BetterWeight Instance { get; private set; }

        /// <summary>
        /// Cache for the original XML defined mass values, in case the user wants to unpatch them mid-game.
        /// </summary>
        private static Dictionary<string, float> MassMap { get; } =  new Dictionary<string, float>();

        /// <summary>
        /// Cache for the calculated values, including stuffed permutations.
        /// </summary>
        public static Dictionary<string, float> CachedMassMap { get; }= new Dictionary<string, float>();

        /// <summary>
        /// Contains all changed defs, theoretically improving performance over recalculating everything each time the mod menu is closed.
        /// </summary>
        private static List<ThingDef> ChangedDefs { get; } = new List<ThingDef>();

        /// <summary>
        /// Contains all stuff defs for faster recalculation.
        /// </summary>
        private static List<ThingDef> StuffDefs { get; } = new List<ThingDef>();

        /// <summary>
        /// List containing the old settings, to be checked against the new settings after the mod menu is closed.
        /// </summary>
        private static BetterWeightSettings OldSettings { get; } = new BetterWeightSettings();

        /// <summary>
        /// The settings of the mod.
        /// </summary>
        internal BetterWeightSettings Settings => _settings ?? (_settings = GetSettings<BetterWeightSettings>());


        /// <summary>
        /// Gets Instance.settings.devMode.
        /// </summary>
        public static bool DevMode => Instance._settings.DevMode;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="content"></param>
        public BetterWeight(ModContentPack content) : base(content)
        {
            Instance = this;
            Harmony harmony = new Harmony("uk.ArchieV.projects.modding.Rimworld.BetterWeight");
            harmony.PatchAll();
        }

        /// <summary>
        /// Calculates all of the masses.
        /// </summary>
        /// <param name="firstLoad"></param>
        public static void CalculateAllMasses(bool firstLoad)
        {
            Log.Message("BetterWeight: (Re-) Calculating all masses...");
            CachedMassMap.Clear();
            List<ThingDef> buildings = new List<ThingDef>();

            foreach (ThingDef def in DefDatabase<ThingDef>.AllDefs)
            {
                if (def.category == ThingCategory.Building)
                {
                    // Add the original value to the mass dictionary on startup
                    if (firstLoad)
                    {
                        MassMap.Add(def.defName, def.BaseMass);
                    }

                    if (ShouldPatch(def))
                    {
                        buildings.Add(def);
                        continue;
                    }

                    // Stuffed buildings will not default back to their original value without this
                    if (MassMap.ContainsKey(def.defName) && !Mathf.Approximately(def.BaseMass, MassMap[def.defName]))
                    {
                        SetMassValueTo(def, MassMap[def.defName]);
                    }
                }

                if (def.IsStuff)
                {
                    StuffDefs.Add(def);
                }
            }

            // Iterate through all buildings to be patched
            foreach (ThingDef buildingDef in buildings)
            {
                DevMessage($"Iterating through building: {buildingDef.defName}");

                // If it's stuffable, calculate every permutation
                if (buildingDef.MadeFromStuff)
                {
                    foreach (ThingDef stuff in CalculatePermutations(buildingDef))
                    {
                        // Only add the permutation if it doesn't already exist
                        string identifier = buildingDef.defName + stuff.defName;

                        if (!firstLoad)
                        {
                            CachedMassMap.Remove(identifier);
                        }

                        if (!CachedMassMap.ContainsKey(identifier))
                        {
                            CachedMassMap.Add(identifier, RoundMass(CalculateMass(buildingDef, stuff.BaseMass)));
                        }
                    }
                }

                PatchMass(buildingDef);
            }
            Log.Message("BetterWeight: Finished (re-) calculating!");
        }

        /// <summary>
        /// Calculate all permutations for the given building.
        /// </summary>
        /// <param name="buildingDef"></param>
        /// <returns></returns>
        private static IEnumerable<ThingDef> CalculatePermutations(ThingDef buildingDef)
        {
            // Go through every StuffCategory for the building
            foreach (StuffCategoryDef stuffCategoryDef in buildingDef.stuffCategories)
            {
                DevMessage($"Iterating through stuffCategories for: {buildingDef.defName}; Now iterating through stuffCategory: {stuffCategoryDef.defName}");

                foreach (ThingDef stuffDef in StuffDefs)
                {
                    DevMessage($"Iterating through stuffCategories for: {buildingDef.defName}; Now iterating through stuffCategory: {stuffCategoryDef.defName}; Checking stuff: {stuffDef.defName}");
                    if (!stuffDef.stuffProps.categories.Contains(stuffCategoryDef)) continue;
                    DevMessage($"Added: Building: {buildingDef.defName}; StuffCategoryDef: {stuffCategoryDef.defName}; Stuff: {stuffDef.defName}; identifier: {buildingDef.defName + stuffDef.defName}");
                    yield return stuffDef;
                }
            }
        }

        /// <summary>
        /// Updates Mass Value of def to given value if it currently has a mass value.
        /// MinifyEverything sets this so is needed to add mass to non-vanilla minifiable items.
        /// </summary>
        /// <param name="def">The thing whose mass should be updated.</param>
        /// <param name="value">The new mass.</param>
        /// <returns>True if the def was updated.</returns>
        private static bool SetMassValueTo(ThingDef def, float value)
        {
            foreach (StatModifier stat in def.statBases)
            {
                if (stat.stat.label != "mass") continue;
                stat.value = value;
                return true;
            }

            return false;
        }

        /// <summary>
        /// Assigns the better mass and creates the respective stat if necessary
        /// </summary>
        /// <param name="def"></param>
        private static void PatchMass(ThingDef def)
        {
            if (SetMassValueTo(def, RoundMass(CalculateMass(def))))
            {
                DevMessage($"BetterWeight: Added: {def.defName}; New weight: {RoundMass(CalculateMass(def))}");
                return;
            }
            
            def.statBases.Add(new StatModifier()
            {
                stat = StatDefOf.Mass,
                value = RoundMass(CalculateMass(def))
            });

            DevMessage($"BetterWeight: Added new mass stat for: {def.defName}");
        }

        public static void LoadOldSettingsValues()
        {
            OldSettings.SetValues(Instance.Settings.DefaultEfficiency, Instance.Settings.NumberOfDpToRoundTo, Instance._settings.RoundToNearest5, Instance._settings.IgnoreStuffMass);
        }
        
        public override void WriteSettings()
        {
            base.WriteSettings();
            if (OldSettings.CalculationSettingsChanged(Instance.Settings))
            {
                CalculateAllMasses(false);
                ChangedDefs.Clear();
                LoadOldSettingsValues();
                return;
            }
            // Recalculate the buildings that have been changed, but only if none of the other settings were touched
            if (ChangedDefs.Count > 0)
            {
                Log.Message("BetterWeight: Recalculating changed buildings...");
                foreach (ThingDef def in ChangedDefs)
                {
                    DevMessage($"Now recalculating {def.defName}");
                    // Remove/add all permutations if it's made from stuff so the harmony patch works properly
                    if (def.MadeFromStuff)
                    {
                        foreach (ThingDef stuffDef in CalculatePermutations(def))
                        {
                            string identifier = def.defName + stuffDef.defName;
                            if (ShouldPatch(def) && !CachedMassMap.ContainsKey(identifier))
                            {
                                CachedMassMap.Add(identifier, RoundMass(CalculateMass(def, stuffDef.BaseMass)));
                            }
                            
                            if (!ShouldPatch(def))
                            {
                                CachedMassMap.Remove(identifier);
                            }
                        }
                    }

                    if (ShouldPatch(def))
                    {
                        PatchMass(def);
                        continue;
                    }

                    foreach (StatModifier stat in def.statBases)
                    {
                        // Set the value back to the original XML defined value
                        if (stat.stat.label == "mass") stat.value = MassMap[def.defName];
                    }
                }

                Log.Message("BetterWeight: Finished recalculating!");
            }
            ChangedDefs.Clear();
        }
        
        /// <summary>
        /// Round the mass based on the settings above
        /// </summary>
        /// <param name="initMass">Initial mass before rounding</param>
        /// <returns></returns>
        private static float RoundMass(float initMass)
        {
            float newMass;

            if (Instance.Settings.RoundToNearest5)
            {
                newMass = (float)Math.Round(initMass * 5f, Instance.Settings.NumberOfDpToRoundTo, MidpointRounding.AwayFromZero) / 5f;
                newMass = (float)Math.Round(newMass, Instance.Settings.NumberOfDpToRoundTo);
            }
            else
            {
                newMass = (float)Math.Round(initMass, Instance.Settings.NumberOfDpToRoundTo, MidpointRounding.AwayFromZero);
            }

            return newMass;
        }

        /// <summary>
        /// Calculate mass recursively. NO ROUNDING IS DONE HERE
        /// </summary>
        /// <param name="thing">The thing to have its new value calculated</param>
        /// <param name="stuffMass">The weight of the stuff</param>
        /// <returns>The (new) mass of the passed value</returns>
        private static float CalculateMass(ThingDef thing, float? stuffMass = null)
        {
            DevWarning("Started CalculateMass");
            DevMessage($"Now calculating mass for: {thing.defName} using stuffMass: {stuffMass}");
            float mass = 0.00f;

            if (thing.MadeFromStuff && stuffMass.HasValue)
            {
                DevMessage($"{thing.defName} is made out of stuff, adding extra weight...");
                if (OldSettings.IgnoreStuffMass)
                {
                    mass += 1 * thing.costStuffCount;
                }
                else
                {
                    mass += stuffMass.Value * thing.costStuffCount;
                }
            }

            if (thing.costList.NullOrEmpty())
            {
                DevMessage($"Could not find any additional ingredients for {thing.defName}");
                return mass == 0F ? 1F : mass * Instance._settings.DefaultEfficiency / 100;
            }

            foreach (ThingDefCountClass part in thing.costList)
            {
                mass += part.thingDef.BaseMass * part.count;
            }

            DevMessage($"Calculated mass for: {thing.defName} using stuffMass: {stuffMass} is {mass * Instance._settings.DefaultEfficiency / 100}");
            return mass == 0F ? 1F : mass * Instance._settings.DefaultEfficiency * 0.01F;
        }


        /// <summary>
        /// If passed value is in listToPatch it should be patched with new weight.
        /// </summary>
        /// <param name="thing">The thing to be checked if it needs patching</param>
        /// <returns>true if it should be patched</returns>
        private static bool ShouldPatch(ThingDef thing)
        {
            return Instance.Settings.ToPatch.Contains(thing);
        }
    }
}