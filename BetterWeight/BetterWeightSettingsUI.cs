using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using Verse;
using System.Linq;
using static ArchieVBetterWeight.DevLogger;

namespace ArchieVBetterWeight;

public partial class BetterWeight
{
    // Control the scroll bars and which is currently selected
    private Vector2 _scrollPositionLeft;
    private Vector2 _scrollPositionRight;
    private List<ThingDef> _leftSelected = [];
    private List<ThingDef> _rightSelected = [];

    /// <summary>
    /// The GUI settings page
    /// </summary>
    /// <param name="inRect"></param>
    public override void DoSettingsWindowContents(Rect inRect)
    {
        this.Settings.EnsureInitialised();

        SortThingDefs(this.Settings.ToPatch);
        SortThingDefs(this.Settings.NotToPatch);

        Rect topRect = inRect.TopPart(0.10f);
        Rect mainRect = inRect.BottomPart(0.90f).TopPart(0.75f);

        Widgets.Label(topRect.TopHalf(), "Changed buildings will be automatically hot swapped");

        Rect leftSide = mainRect.LeftPart(0.46f);
        Rect rightSide = mainRect.RightPart(0.46f);

        #region Logging Settings
        Rect devModeToggleRect = inRect.RightPart(0.06f).TopPart(0.04f);
        Widgets.CheckboxLabeled(devModeToggleRect, "Dev", ref Instance.Settings.DevMode);
        TooltipHandler.TipRegion(devModeToggleRect, "Whether Dev logging should be done. Mainly for developer usage");
        #endregion

        List<ThingDef> notToPatch = DefDatabase<ThingDef>.AllDefsListForReading.Where(def => this.Settings.NotToPatch.Contains(def.defName)).ToList();
        List<ThingDef> toPatch = DefDatabase<ThingDef>.AllDefsListForReading.Where(def => this.Settings.ToPatch.Contains(def.defName)).ToList();
        notToPatch = notToPatch.OrderBy(def => def.defName).ToList();
        toPatch = toPatch.OrderBy(def => def.defName).ToList();
        this._leftSelected = GenerateSelectionWindow("leftSide", leftSide, notToPatch, "Use Default Mass", "All things in this category will not be affected by BetterWeight and will instead use their default mass", ref this._scrollPositionLeft, this._leftSelected);
        this._rightSelected = GenerateSelectionWindow("rightSide", rightSide, toPatch, "Use BetterWeight", "", ref this._scrollPositionRight, this._rightSelected);

        #region Centre buttons
        // ----------------------------------------------------------------------------------------------------------------
        //                                                  Central buttons
        // ----------------------------------------------------------------------------------------------------------------
        // Right arrow
        // Moving from NotToPatch to ToPatch (Left side to right side)
        if (Widgets.ButtonImage(
                butRect: mainRect.BottomPart(pct: 0.6f).TopPart(pct: 0.1f).RightPart(pct: 0.525f)
                    .LeftPart(pct: 0.1f).RightPart(0.5f), tex: TexUI.ArrowTexRight))
        {
            // Add and remove them from correct lists
            foreach (ThingDef thing in this._leftSelected)
            {
                this.Settings.ToPatch.Add(thing.defName);
                this.Settings.NotToPatch.Remove(thing.defName);
                if (!ChangedDefs.Contains(thing)) ChangedDefs.Add(thing);
            }

            this._leftSelected = new List<ThingDef>();
        }
        // Left arrow
        // Moving from ToPatch to NotToPatch (Right side to left side)
        if (Widgets.ButtonImage(
                butRect: mainRect.BottomPart(pct: 0.6f).TopPart(pct: 0.1f).RightPart(pct: 0.525f)
                    .LeftPart(pct: 0.1f).LeftPart(0.5f), tex: TexUI.ArrowTexLeft))
        {
            foreach (ThingDef thing in this._rightSelected)
            {
                this.Settings.NotToPatch.Add(thing.defName);
                this.Settings.ToPatch.Remove(thing.defName);
                if (!ChangedDefs.Contains(thing)) ChangedDefs.Add(thing);
            }

            this._rightSelected = new List<ThingDef>();
        }

        // Reset button
        Rect resetButton = mainRect.BottomPart(pct: 0.7f).TopPart(pct: 0.1f).RightPart(pct: 0.525f).LeftPart(0.1f);
        TooltipHandler.TipRegion(resetButton, "Reset both lists to default");
        if (Widgets.ButtonText(resetButton, "Reset"))
        {
            Instance.Settings.SetListsToDefault();
            CalculateAllMasses(Instance.Settings, false);
            base.DoSettingsWindowContents(inRect);
        }
        #endregion

        #region Bottom buttons
        // ----------------------------------------------------------------------------------------------------------------
        //                                              Bottom Options
        // ----------------------------------------------------------------------------------------------------------------
        Rect otherSettingsRect = inRect.BottomPart(0.90f).BottomPart(0.20f);

        // Left side
        Rect otherSettingsLeft = otherSettingsRect.LeftPart(0.45f);

        // numberOfDpToRoundTo. Int with min and max val
        Rect numDecimalsRect = otherSettingsLeft.TopHalf();
        Rect numDecimalsLabel = numDecimalsRect.LeftHalf();
        Rect numDecimalsSlider = numDecimalsRect.RightHalf().BottomPart(0.7f);

        Widgets.Label(numDecimalsLabel, "Number of Decimal Places to Round Masses to");
        Instance.Settings.NumberOfDpToRoundTo = (int)Math.Round(Widgets.HorizontalSlider(
                numDecimalsSlider,
                Instance.Settings.NumberOfDpToRoundTo,
                0f,
                2f,
                false,
                null,
                "0",
                "2"),
            MidpointRounding.AwayFromZero);

        // Ignore stuff mass
        Rect ignoreStuffMassRect = otherSettingsLeft.BottomHalf().TopHalf();
        Widgets.CheckboxLabeled(ignoreStuffMassRect, "Ignore stuff mass", ref Instance.Settings.IgnoreStuffMass);
        TooltipHandler.TipRegion(ignoreStuffMassRect, "Ignore how heavy stuffMass actually is (E.g. Uranium, Steel). Only useful with 'Stuff Mass Matters' installed.");

        // Round to nearest 5
        Rect nearest5Rect = otherSettingsLeft.BottomHalf().BottomHalf();
        Widgets.CheckboxLabeled(nearest5Rect, "Round to nearest 5", ref Instance.Settings.RoundToNearest5);
        TooltipHandler.TipRegion(nearest5Rect, "Whether to round the lowest digit of the calculated mass to 5");

        // Right side
        Rect otherSettingsRight = otherSettingsRect.RightPart(0.45f);

        // defaultEfficiency. Float with min and max val
        Rect efficiencyRect = otherSettingsRight.TopHalf();
        Rect efficiencyLabel = efficiencyRect.LeftHalf().BottomPart(0.7f);
        Rect efficiencySlider = efficiencyRect.RightHalf();

        Widgets.Label(efficiencyLabel, "Efficiency");
        TooltipHandler.TipRegion(efficiencyLabel, "A higher number means a higher Mass\n" +
                                                   "Mass = Sum of all components × Efficiency");

        Instance.Settings.Efficiency = Widgets.HorizontalSlider(efficiencySlider,
            Instance.Settings.Efficiency,
            5, 
            300,
            false, 
            Instance.Settings.Efficiency.ToString(CultureInfo.InvariantCulture),
            "5",
            "300",
            5);

        // Reset extra settings
        Rect resetExtraButton = otherSettingsRight.BottomHalf().BottomPart(0.5f).RightPart(0.8f);
        TooltipHandler.TipRegion(resetExtraButton, "Reset settings default values (Except lists)");

        if (Widgets.ButtonText(resetExtraButton, "Reset other settings"))
        {
            Instance.Settings.SetDefaultMathsValues();
        }
        #endregion

        base.DoSettingsWindowContents(inRect);
    }

    private static List<ThingDef> GenerateSelectionWindow(
        string sideName,
        Rect rect,
        List<ThingDef> thingDefs,
        string title,
        string titleToolTip,
        ref Vector2 scrollPosition,
        List<ThingDef> selectedArray)
    {
        float num = 0f;
            
        Rect viewRect = new Rect(x: 0f, y: 0f, width: rect.width - 30, height: thingDefs.Count * 30f);
    
        Rect titleRect = new Rect(x: rect.xMin, y: rect.yMin - 30, width: viewRect.width - 10, height: 30);
        Widgets.Label(titleRect, title);
        TooltipHandler.TipRegion(titleRect, titleToolTip);
    
        Widgets.BeginScrollView(outRect: rect, scrollPosition: ref scrollPosition, viewRect: viewRect);
    
        foreach (ThingDef thing in thingDefs)
        {
            Rect rowRect = new Rect(x: 5, y: num, width: viewRect.width - 10, height: 30);
            Widgets.DrawHighlightIfMouseover(rect: rowRect);
    
            // The name and icon of the thing
            Widgets.DefLabelWithIcon(rowRect, thing);
    
            // Say if this "thing" is by default patched or not
            if (BetterWeightDefaultLists.DefaultToPatch.Contains(thing.defName))
            {
                Rect rightPartRow = rowRect.RightPartPixels(47 + 25);
                Widgets.Label(rightPartRow, "BW");
            }
    
            // Logic for thingDef clicked
            if (Widgets.ButtonInvisible(butRect: rowRect))
            {
                // Ctrl click lets you select 2+ before moving them
                if (Event.current.control || Event.current.command)
                {
                    DevMessage($"Ctrl/Cmd clicked{sideName}\nBefore:");
                    DevMessage(string.Join(", ", selectedArray));
    
                    selectedArray.Add(thing);
    
                    DevMessage("After:");
                    DevMessage(string.Join(", ", selectedArray));
                }
                else
                {
                    // Shift click selects all between last clicked and most recently clicked
                    if (Event.current.shift)
                    {
                        if (selectedArray.Count > 0)
                        {
                            int lastSelectedIndex = thingDefs.IndexOf(selectedArray[selectedArray.Count - 1]);
                            int currentSelectedIndex = thingDefs.IndexOf(thing);
                            selectedArray = currentSelectedIndex > lastSelectedIndex
                                ? thingDefs.GetRange(lastSelectedIndex,
                                    currentSelectedIndex - lastSelectedIndex + 1)
                                : thingDefs.GetRange(currentSelectedIndex,
                                    lastSelectedIndex - currentSelectedIndex);
                        }
                        else
                        {
                            selectedArray = [thing];
                        }
                    }
                    // Normal click clears the currently selected
                    else
                    {
                        selectedArray.Clear();
                        selectedArray.Add(thing);
                    }
                }
            }
            if (selectedArray.Contains(thing))
            {
                Widgets.DrawHighlightSelected(rowRect);
            }
    
            num += 30f;
        }
            
        Widgets.EndScrollView();
    
        return selectedArray;
    }
        
    /// <summary>
    /// Override SettingsCategory to show up in the list of settings.
    /// </summary>
    /// <returns>The (translated) mod name.</returns>
    public override string SettingsCategory()
    {
        return "BetterWeight";
    }
}