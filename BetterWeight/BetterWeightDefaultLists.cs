using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace ArchieVBetterWeight;

[StaticConstructorOnStartup]
public static class BetterWeightDefaultLists
{
    public static List<string> DefaultToPatch { get; }
    public static List<string> DefaultNotToPatch { get; }

    static BetterWeightDefaultLists()
    {
        // This must run after DefDatabase has been loaded
        DefaultToPatch = GenerateDefaultListToPatch();
        DefaultNotToPatch = GenerateDefaultListToNotPatch();
        
        BetterWeight.Instance.Settings.EnsureInitialised();
    }
    
    private static List<string> GenerateDefaultListToPatch()
    {
        var list = GenerateDefaultList(IsStrangeMass);
        BetterWeight.SortThingDefs(list);
        return list;
    }

    /// <summary>
    /// Generates list of ThingDefs that are, by default, not to be patched.
    /// </summary>
    /// <returns>List of thingDefs that should not have a new mass calculated by default</returns>
    private static List<string> GenerateDefaultListToNotPatch()
    {
        var list = GenerateDefaultList(mass => !IsStrangeMass(mass));
        BetterWeight.SortThingDefs(list);
        return list;
    }

    private static List<string> GenerateDefaultList(Func<float, bool> massFilter)
    {
        List<ThingDef> things = DefDatabase<ThingDef>.AllDefsListForReading;
        
        return things.Where(thing =>
                thing.category == ThingCategory.Building &&
                massFilter(thing.BaseMass) &&
                (thing.costList != null || thing.costStuffCount != 0))
            .Select(def => def.defName)
            .ToList();
    }


    /// <summary>
    /// If the given mass does not seem like it was added as part of a building's XML.
    /// Strange if mass is 0/1, has more than 2 decimal places, final digit is neither 0 nor 5.
    /// </summary>
    /// <param name="mass"></param>
    /// <returns></returns>
    private static bool IsStrangeMass(float mass)
    {
        // In 1.5 a change was made that means mass may be calculated as something other than 1 when one isn't set
        // Before 1.5 all non-set masses would just default to 1 but now they always look strange so can be worked
        // out with this method instead.
        int decimalPlaces = GetDecimalPlaces(mass);
        int finalDigit = (int)(Math.Pow(10, decimalPlaces) * mass) % 10;

        return Mathf.Approximately(mass, 0) ||
               Mathf.Approximately(mass, 1) ||
               decimalPlaces > 2 ||
               (finalDigit != 0 && finalDigit != 5); 
    }

    private static int GetDecimalPlaces(float num)
    {
        num = Math.Abs(num); // Make sure it is positive
        num -= (int)num;     // Remove the integer part of the number
        int decimalPlaces = 0;
        while (num > 0)
        {
            decimalPlaces++;
            num *= 10;
            num -= (int)num;
        }
        return decimalPlaces;
    }
}