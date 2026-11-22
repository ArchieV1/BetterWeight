using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using static ArchieVBetterWeight.DevLogger;


namespace ArchieVBetterWeight
{
    public partial class BetterWeight
    {
        #region SettingsMenu
        /// ---------------------------------------------------------------------------------------------------------------------
        ///                                             Settings menu
        /// ---------------------------------------------------------------------------------------------------------------------


        // Control the scroll bars and which is currently selected
        // Outside of the func so they're remembered
        private Vector2 _scrollPositionLeft;
        private Vector2 _scrollPositionRight;
        private List<ThingDef> _leftSelected = new List<ThingDef>();
        private List<ThingDef> _rightSelected = new List<ThingDef>();

        /// <summary>
        /// The GUI settings page
        /// </summary>
        /// <param name="inRect"></param>
        public override void DoSettingsWindowContents(Rect inRect)
        {
            // Sort the lists alphabetically
            SortListNotToPatchListToPatch();

            base.DoSettingsWindowContents(inRect: inRect);


            Rect topRect = inRect.TopPart(0.10f);
            Rect mainRect = inRect.BottomPart(0.90f).TopPart(0.75f);

            Widgets.Label(topRect.TopHalf(), "Changed buildings will be automatically hot swapped");

            Rect leftSide = mainRect.LeftPart(0.46f);
            Rect rightSide = mainRect.RightPart(0.46f);


            // ----------------------------------------------------------------------------------------------------------------
            //                                              Dev Options
            // ----------------------------------------------------------------------------------------------------------------
            Rect devModeToggleRect = inRect.RightPart(0.06f).TopPart(0.04f);
            Widgets.CheckboxLabeled(devModeToggleRect, "Dev", ref Instance.Settings.DevMode);

            List<ThingDef> GenerateSelectionWindow(string sideStr, Rect sideRect, List<ThingDef> list, string title, string titleToolTip, ref Vector2 scrollPosition, List<ThingDef> selectedArray)
            {
                float num = 0f;

                Rect viewRect = new Rect(x: 0f, y: 0f, width: sideRect.width - 30, height: list.Count * 30f);

                Rect titleRect = new Rect(x: sideRect.xMin, y: sideRect.yMin - 30, width: viewRect.width - 10, height: 30);
                Widgets.Label(titleRect, title);
                if (Mouse.IsOver(titleRect))
                {
                    TooltipHandler.TipRegion(titleRect, titleToolTip);
                }

                Widgets.BeginScrollView(outRect: sideRect, scrollPosition: ref scrollPosition, viewRect: viewRect);

                foreach (ThingDef thing in list)
                {
                    Rect rowRect = new Rect(x: 5, y: num, width: viewRect.width - 10, height: 30);
                    Widgets.DrawHighlightIfMouseover(rect: rowRect);

                    // The name and icon of the thing
                    Widgets.DefLabelWithIcon(rowRect, thing);

                    // Say if this "thing" is by default patched or not
                    if (Settings.DefaultToPatch.Contains(thing))
                    {
                        Rect rightPartRow = rowRect.RightPartPixels(47 + 25);
                        Widgets.Label(rightPartRow, "BW Default");
                    }

                    // Logic for thingDef clicked
                    if (Widgets.ButtonInvisible(butRect: rowRect))
                    {
                        // Ctrl click lets you select 2+ before moving them
                        if (Event.current.control || Event.current.command)
                        {
                            DevMessage($"Ctrl/Cmd clicked{sideStr}\nBefore:");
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
                                    int lastSelectedIndex = list.IndexOf(selectedArray[selectedArray.Count - 1]);
                                    int currentSelectedIndex = list.IndexOf(thing);
                                    selectedArray = currentSelectedIndex > lastSelectedIndex
                                        ? list.GetRange(lastSelectedIndex,
                                            currentSelectedIndex - lastSelectedIndex + 1)
                                        : list.GetRange(currentSelectedIndex,
                                            lastSelectedIndex - currentSelectedIndex);
                                }
                                else
                                {
                                    selectedArray = new List<ThingDef>() { thing };
                                }
                            }
                            // Normal click clears the currently selected
                            else
                            {
                                selectedArray = new List<ThingDef>() { thing };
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

            _leftSelected = GenerateSelectionWindow("leftSide", leftSide, Settings.NotToPatch, "Use Default Mass", "All things in this category will not be effected by BetterMass and will instead use their default mass", ref _scrollPositionLeft, _leftSelected);
            _rightSelected = GenerateSelectionWindow("rightSide", rightSide, Settings.ToPatch, "Use BetterWeight", "", ref _scrollPositionRight, _rightSelected);

            #region Centre buttons
            // ----------------------------------------------------------------------------------------------------------------
            //                                                  Central buttons
            // ----------------------------------------------------------------------------------------------------------------
            // Right arrow
            // Moving from NotToPatch to ToPatch (Left side to right side)
            if (Widgets.ButtonImage(
                butRect: mainRect.BottomPart(pct: 0.6f).TopPart(pct: 0.1f).RightPart(pct: 0.525f)
                    .LeftPart(pct: 0.1f).RightPart(0.5f), tex: TexUI.ArrowTexRight) && _leftSelected != null)
            {
                // Add and remove them from correct lists
                foreach (ThingDef thing in _leftSelected)
                {
                    Settings.ToPatch.Add(thing);
                    Settings.NotToPatch.Remove(thing);
                    if (!ChangedDefs.Contains(thing)) ChangedDefs.Add(thing);
                }
                _leftSelected = new List<ThingDef>();
            }
            // Left arrow
            // Moving from ToPatch to NotToPatch (Right side to left side)
            if (Widgets.ButtonImage(
                butRect: mainRect.BottomPart(pct: 0.6f).TopPart(pct: 0.1f).RightPart(pct: 0.525f)
                    .LeftPart(pct: 0.1f).LeftPart(0.5f), tex: TexUI.ArrowTexLeft) && _rightSelected != null)
            {
                foreach (ThingDef thing in _rightSelected)
                {
                    Settings.NotToPatch.Add(thing);
                    Settings.ToPatch.Remove(thing);
                    if (!ChangedDefs.Contains(thing)) ChangedDefs.Add(thing);
                }
                _rightSelected = new List<ThingDef>();
            }

            // Reset button
            Rect resetButton = mainRect.BottomPart(pct: 0.7f).TopPart(pct: 0.1f).RightPart(pct: 0.525f).LeftPart(0.1f);
            if (Widgets.ButtonText(resetButton, "Reset"))
            {
                SetListsToDefault();
                CalculateAllMasses(false);
                base.DoSettingsWindowContents(inRect);
            }
            if (Mouse.IsOver(resetButton))
            {
                TooltipHandler.TipRegion(resetButton, "Reset both lists to default");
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
                "2",
                -1),
                MidpointRounding.AwayFromZero);
            
            // Ignore stuff mass
            Rect ignoreStuffMassRect = otherSettingsLeft.BottomHalf().TopHalf();
            Widgets.CheckboxLabeled(ignoreStuffMassRect, "Ignore stuff mass", ref Instance.Settings.IgnoreStuffMass);
            
            // Round to nearest 5
            Rect nearest5Rect = otherSettingsLeft.BottomHalf().BottomHalf();
            Widgets.CheckboxLabeled(nearest5Rect, "Round to nearest 5", ref Instance.Settings.RoundToNearest5);

            // Right side
            Rect otherSettingsRight = otherSettingsRect.RightPart(0.45f);

            // defaultEfficiency. Float with min and max val
            Rect efficiencyRect = otherSettingsRight.TopHalf();
            Rect efficiencyLabel = efficiencyRect.LeftHalf().BottomPart(0.7f);
            Rect efficiencySlider = efficiencyRect.RightHalf();

            Widgets.Label(efficiencyLabel, "Efficiency");
            if (Mouse.IsOver(efficiencyLabel))
            {
                TooltipHandler.TipRegion(efficiencyLabel, "A higher number means a higher BetterWeight\n" +
                    "BetterWeight = Sum of all components × Efficiency");
            }

            Instance.Settings.DefaultEfficiency = Widgets.HorizontalSlider(efficiencySlider,
                Instance.Settings.DefaultEfficiency,
                5, 
                300,
                false, 
                Instance.Settings.DefaultEfficiency.ToString(),
                "5",
                "300",
                5);

            // Reset extra settings
            Rect resetExtraButton = otherSettingsRight.BottomHalf().BottomPart(0.5f).RightPart(0.8f);

            if (Mouse.IsOver(resetExtraButton))
            {
                TooltipHandler.TipRegion(resetExtraButton, "Reset settings that are not the lists to their default values");
            }
            if (Widgets.ButtonText(resetExtraButton, "Reset other settings"))
            {
                ResetOtherSettings();
            }
            #endregion

            base.DoSettingsWindowContents(inRect);
        }

        /// <summary>
        /// Override SettingsCategory to show up in the list of settings.
        /// </summary>
        /// <returns>The (translated) mod name.</returns>
        public override string SettingsCategory()
        {
            return "BetterWeight";
        }

        #endregion
        
        #region SettingsFunctions
        /// ---------------------------------------------------------------------------------------------------------------------
        ///                                             Settings functions
        /// ---------------------------------------------------------------------------------------------------------------------

        /// <summary>
        /// Set ToPatch and NotToPatch to their default lists from the lists that are generated at game start
        /// </summary>
        private static void SetListsToDefault()
        {
            Instance.Settings.ToPatch = Instance.Settings.DefaultToPatch;
            Instance.Settings.NotToPatch = Instance.Settings.DefaultNotToPatch;
        }

        /// <summary>
        /// Generate DefaultToPatch and DefaultNotToPatch for the settings menu
        /// </summary>
        private static void GenerateDefaultLists()
        {
            Instance.Settings.DefaultToPatch = GenerateDefaultListToPatch();
            Instance.Settings.DefaultNotToPatch = GenerateDefaultListToNotPatch();
        }

        /// <summary>
        /// Sort ToPatch and NotToPatch alphabetically
        /// </summary>
        private static void SortListNotToPatchListToPatch()
        {
            // Order the lists by name if they have any stuff in the lists
            if (!Instance.Settings.NotToPatch.NullOrEmpty())
            {
                Instance.Settings.NotToPatch = Instance.Settings.NotToPatch.OrderBy(keySelector: kS => kS.defName).ToList();
            }

            if (!Instance.Settings.ToPatch.NullOrEmpty())
            {
                Instance.Settings.ToPatch = Instance.Settings.ToPatch.OrderBy(keySelector: kS => kS.defName).ToList();
            }
        }

        /// <summary>
        /// Reset all settings to default
        /// </summary>
        public static void ResetSettings()
        {
            ResetOtherSettings();
            SetListsToDefault();
        }

        /// <summary>
        /// Reset default defaultEfficiency, roundToNearest5 and numberOfDPToRoundTo
        /// </summary>
        private static void ResetOtherSettings()
        {
            Instance.Settings.DefaultEfficiency = 65f;
            Instance.Settings.RoundToNearest5 = true;
            Instance.Settings.NumberOfDpToRoundTo = 0;
            Instance.Settings.IgnoreStuffMass = false;
        }

        /// <summary>
        /// If settings are null for some reason (First install the lists will be blank) then set them
        /// </summary>
        public static void SetDefaultSettingsIfNeeded()
        {
            DevWarning("SetDefaultSettingsIfNeeded");

            // Generate the default lists every time to make sure they are correct and save them for the settings menu
            GenerateDefaultLists();

            // If just one is blank that could just be config. If both are blank there's an issue
            if (Instance.Settings.NotToPatch.NullOrEmpty() && Instance.Settings.ToPatch.NullOrEmpty())
            {
                SetListsToDefault();
            }
            
            if (Instance.Settings.DefaultEfficiency.Equals(0))
            {
                Instance.Settings.DefaultEfficiency = 65f;
            }
            
            if (Instance.Settings.RoundToNearest5.Equals(null))
            {
                Instance.Settings.RoundToNearest5 = true;
            }

            if (Instance.Settings.NumberOfDpToRoundTo.Equals(null))
            {
                Instance.Settings.NumberOfDpToRoundTo = 0;
            }

            if (Instance.Settings.IgnoreStuffMass.Equals(null))
            {
                Instance.Settings.IgnoreStuffMass = false;   
            }
        }

        /// <summary>
        /// Generate list of ThingDefs that are, by default, to be patched.
        /// Category = Building && baseMass = 1 && (has either costList or costStuffCount)
        /// </summary>
        /// <returns>List of thingDefs that should have a new mass calculated by default</returns>
        private static List<ThingDef> GenerateDefaultListToPatch()
        {
            List<ThingDef> things = DefDatabase<ThingDef>.AllDefsListForReading;

            return things.Where(thing =>
                    thing.category == ThingCategory.Building &&
                    IsStrangeMass(thing.BaseMass) &&
                    (thing.costList != null || thing.costStuffCount != 0))
                .ToList();
        }
        
        /// <summary>
        /// Generates list of ThingDefs that are, by default, not to be patched.
        /// </summary>
        /// <returns>List of thingDefs that should not have a new mass calculated by default</returns>
        private static List<ThingDef> GenerateDefaultListToNotPatch()
        {
            List<ThingDef> things = DefDatabase<ThingDef>.AllDefsListForReading;

            return things.Where(thing =>
                    thing.category == ThingCategory.Building &&
                    !IsStrangeMass(thing.BaseMass) &&
                    (thing.costList != null || thing.costStuffCount != 0))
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
        #endregion
    }
}