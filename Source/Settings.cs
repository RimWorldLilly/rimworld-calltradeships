using System;
using System.Collections.Generic;
using System.Reflection;
using RimWorld;
using UnityEngine;
using Verse;

namespace CallTradeShips
{
    public class Settings : ModSettings
    {
        public static Settings Current { get; internal set; }

        public int Cost = 500;
        public bool AllowOrbitalTraders_ForTraderShipsMod = true;
        public bool EnableTraderShipsLander = true;

        private List<string> enabledTraderKindDefNames = new List<string>();
        private bool traderSelectionInitialized;

        private static bool traderShipsChecked;
        private static bool usingTraderShipsMod;
        private static List<TraderKindDef> orbitalTraderDefs;

        public override void ExposeData()
        {
            base.ExposeData();

            Scribe_Values.Look(ref Cost, "CallTradeShip.Cost", 500);
            Scribe_Values.Look(ref AllowOrbitalTraders_ForTraderShipsMod, "AllowOrbitalTraders_ForTraderShipsMod", true);
            Scribe_Values.Look(ref EnableTraderShipsLander, "EnableTraderShipsLander", true);
            Scribe_Values.Look(ref traderSelectionInitialized, "TraderSelectionInitialized", false);
            Scribe_Collections.Look(ref enabledTraderKindDefNames, "EnabledTraderKindDefNames", LookMode.Value);

            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (enabledTraderKindDefNames == null)
                    enabledTraderKindDefNames = new List<string>();

                Cost = Mathf.Clamp(Cost, 0, 100000);
            }
        }

        public bool EnsureTraderSelectionInitialized()
        {
            if (traderSelectionInitialized)
                return false;

            List<TraderKindDef> traders = GetOrbitalTraderDefs();
            if (traders.Count == 0)
                return false;

            foreach (TraderKindDef trader in traders)
            {
                if (!enabledTraderKindDefNames.Contains(trader.defName))
                    enabledTraderKindDefNames.Add(trader.defName);
            }

            traderSelectionInitialized = true;
            return true;
        }

        public bool IsTraderEnabled(TraderKindDef trader)
        {
            return trader != null && enabledTraderKindDefNames.Contains(trader.defName);
        }

        public void SetTraderEnabled(TraderKindDef trader, bool enabled)
        {
            if (trader == null)
                return;

            bool currentlyEnabled = enabledTraderKindDefNames.Contains(trader.defName);
            if (enabled && !currentlyEnabled)
                enabledTraderKindDefNames.Add(trader.defName);
            else if (!enabled && currentlyEnabled)
                enabledTraderKindDefNames.Remove(trader.defName);
        }

        public void SetAllTradersEnabled(bool enabled)
        {
            EnsureTraderSelectionInitialized();
            if (!enabled)
            {
                enabledTraderKindDefNames.Clear();
                traderSelectionInitialized = true;
                return;
            }

            foreach (TraderKindDef trader in GetOrbitalTraderDefs())
            {
                if (!enabledTraderKindDefNames.Contains(trader.defName))
                    enabledTraderKindDefNames.Add(trader.defName);
            }

            traderSelectionInitialized = true;
        }

        public static List<TraderKindDef> GetOrbitalTraderDefs()
        {
            if (orbitalTraderDefs != null)
                return orbitalTraderDefs;

            orbitalTraderDefs = new List<TraderKindDef>();
            foreach (TraderKindDef trader in DefDatabase<TraderKindDef>.AllDefsListForReading)
            {
                if (trader.orbital)
                    orbitalTraderDefs.Add(trader);
            }

            orbitalTraderDefs.Sort(delegate (TraderKindDef left, TraderKindDef right)
            {
                string leftMod = left.modContentPack == null ? string.Empty : left.modContentPack.Name;
                string rightMod = right.modContentPack == null ? string.Empty : right.modContentPack.Name;
                int modComparison = StringComparer.OrdinalIgnoreCase.Compare(leftMod, rightMod);
                if (modComparison != 0)
                    return modComparison;

                return StringComparer.OrdinalIgnoreCase.Compare(left.label, right.label);
            });

            return orbitalTraderDefs;
        }

        public static bool IsUsingTraderShipsMod()
        {
            if (!traderShipsChecked)
            {
                foreach (ModContentPack pack in LoadedModManager.RunningMods)
                {
                    foreach (Assembly assembly in pack.assemblies.loadedAssemblies)
                    {
                        if (assembly.GetName().Name.Equals("TraderShips", StringComparison.OrdinalIgnoreCase))
                        {
                            usingTraderShipsMod = true;
                            break;
                        }
                    }

                    if (usingTraderShipsMod)
                        break;
                }

                traderShipsChecked = true;
            }

            return usingTraderShipsMod;
        }
    }

    public class SettingsController : Mod
    {
        private const float RowHeight = 28f;
        private const float GroupHeaderHeight = 25f;

        private readonly Settings settings;
        private string costBuffer;
        private Vector2 traderScrollPosition = Vector2.zero;

        public SettingsController(ModContentPack content) : base(content)
        {
            settings = GetSettings<Settings>();
            Settings.Current = settings;
            costBuffer = settings.Cost.ToString();
        }

        public override string SettingsCategory()
        {
            return "CallTradeShips.ModName".Translate();
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            if (settings == null)
                return;

            bool settingsChanged = settings.EnsureTraderSelectionInitialized();

            float y = inRect.yMin;
            Widgets.Label(new Rect(inRect.xMin, y, 130f, 30f), "CallTradeShips.Cost".Translate());
            string updatedCostBuffer = Widgets.TextField(new Rect(inRect.xMin + 140f, y, 110f, 30f), costBuffer);
            if (updatedCostBuffer != costBuffer)
                costBuffer = updatedCostBuffer;

            if (int.TryParse(costBuffer, out int parsedCost))
            {
                int normalizedCost = Mathf.Clamp(parsedCost, 0, 100000);
                if (settings.Cost != normalizedCost)
                {
                    settings.Cost = normalizedCost;
                    settingsChanged = true;
                }
            }

            y += 38f;

            if (Settings.IsUsingTraderShipsMod())
            {
                bool enableLander = settings.EnableTraderShipsLander;
                DrawCheckboxRow(new Rect(inRect.xMin, y, inRect.width, RowHeight), "CallTradeShips.EnableTraderShipsLander".Translate(), ref enableLander);
                if (enableLander != settings.EnableTraderShipsLander)
                {
                    settings.EnableTraderShipsLander = enableLander;
                    settingsChanged = true;
                }

                y += RowHeight;

                bool allowOrbital = settings.AllowOrbitalTraders_ForTraderShipsMod;
                DrawCheckboxRow(new Rect(inRect.xMin, y, inRect.width, RowHeight), "CallTradeShips.AllowOrbitalTraders".Translate(), ref allowOrbital);
                if (allowOrbital != settings.AllowOrbitalTraders_ForTraderShipsMod)
                {
                    settings.AllowOrbitalTraders_ForTraderShipsMod = allowOrbital;
                    settingsChanged = true;
                }

                y += RowHeight;
            }

            List<TraderKindDef> traders = Settings.GetOrbitalTraderDefs();
            int selectedCount = 0;
            float viewHeight = 0f;
            string previousMod = null;

            foreach (TraderKindDef trader in traders)
            {
                string modName = trader.modContentPack == null ? "Unknown" : trader.modContentPack.Name;
                if (!string.Equals(previousMod, modName, StringComparison.OrdinalIgnoreCase))
                {
                    viewHeight += GroupHeaderHeight;
                    previousMod = modName;
                }

                viewHeight += RowHeight;
                if (settings.IsTraderEnabled(trader))
                    selectedCount++;
            }

            Widgets.Label(new Rect(inRect.xMin, y, inRect.width, 26f), "CallTradeShips.Traders".Translate());
            y += 27f;

            float buttonWidth = 112f;
            if (Widgets.ButtonText(new Rect(inRect.xMin, y, buttonWidth, 26f), "CallTradeShips.SelectAll".Translate()))
            {
                settings.SetAllTradersEnabled(true);
                settingsChanged = true;
            }

            if (Widgets.ButtonText(new Rect(inRect.xMin + buttonWidth + 8f, y, buttonWidth, 26f), "CallTradeShips.DeselectAll".Translate()))
            {
                settings.SetAllTradersEnabled(false);
                settingsChanged = true;
            }

            Widgets.Label(
                new Rect(inRect.xMin + (buttonWidth * 2f) + 26f, y, Mathf.Max(0f, inRect.width - (buttonWidth * 2f) - 26f), 26f),
                "CallTradeShips.SelectedCount".Translate(selectedCount, traders.Count));

            y += 32f;

            Rect outRect = new Rect(inRect.xMin, y, inRect.width, Mathf.Max(0f, inRect.yMax - y));
            if (outRect.height > 0f)
            {
                if (traders.Count == 0)
                {
                    Widgets.Label(outRect, "CallTradeShips.NoOrbitalTraders".Translate());
                }
                else
                {
                    Rect viewRect = new Rect(0f, 0f, Mathf.Max(0f, outRect.width - 16f), Mathf.Max(outRect.height, viewHeight));
                    Widgets.BeginScrollView(outRect, ref traderScrollPosition, viewRect);

                    float rowY = 0f;
                    previousMod = null;

                    foreach (TraderKindDef trader in traders)
                    {
                        string modName = trader.modContentPack == null ? "Unknown" : trader.modContentPack.Name;
                        if (!string.Equals(previousMod, modName, StringComparison.OrdinalIgnoreCase))
                        {
                            Widgets.Label(new Rect(0f, rowY, viewRect.width, GroupHeaderHeight), modName);
                            rowY += GroupHeaderHeight;
                            previousMod = modName;
                        }

                        bool enabled = settings.IsTraderEnabled(trader);
                        Widgets.Checkbox(new Vector2(4f, rowY + 2f), ref enabled, 24f);
                        Widgets.Label(new Rect(34f, rowY, Mathf.Max(0f, viewRect.width - 38f), RowHeight), trader.LabelCap.ToString());

                        if (enabled != settings.IsTraderEnabled(trader))
                        {
                            settings.SetTraderEnabled(trader, enabled);
                            settingsChanged = true;
                        }

                        rowY += RowHeight;
                    }

                    Widgets.EndScrollView();
                }
            }

            if (settingsChanged)
                WriteSettings();
        }

        private static void DrawCheckboxRow(Rect rect, string label, ref bool value)
        {
            Widgets.Checkbox(new Vector2(rect.xMin + 2f, rect.yMin + 2f), ref value, 24f);
            Widgets.Label(new Rect(rect.xMin + 32f, rect.yMin, Mathf.Max(0f, rect.width - 34f), rect.height), label);
        }
    }
}
