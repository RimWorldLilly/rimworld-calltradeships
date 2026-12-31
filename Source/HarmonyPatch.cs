using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using static CallTradeShips.Job_CallTradeShip;

namespace CallTradeShips
{
    [StaticConstructorOnStartup]
    internal static class Main
    {
        static Main()
        {
            var harmony = new Harmony("com.calltradeships.rimworld.mod");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }
    }

    [HarmonyPatch(typeof(FloatMenuMakerMap), nameof(FloatMenuMakerMap.GetOptions))]
    internal static class Patch_FloatMenuMakerMap_GetOptions
    {
        private static readonly JobDef callTradeShip = DefDatabase<JobDef>.GetNamed("CallTradeShip", true);

        [HarmonyPriority(Priority.Last)]
        private static void Postfix(List<Pawn> selectedPawns, Vector3 clickPos, ref List<FloatMenuOption> __result)
        {
            Settings settings = Settings.Current;
            if (settings == null || __result == null || selectedPawns == null || selectedPawns.Count != 1)
                return;

            if (settings.EnsureTraderSelectionInitialized())
                settings.Mod?.WriteSettings();

            Pawn pawn = selectedPawns[0];
            Map map = pawn == null ? null : pawn.Map;
            if (map == null)
                return;

            IntVec3 clickedCell = IntVec3.FromVector3(clickPos);
            if (!clickedCell.InBounds(map))
                return;

            foreach (Thing thing in clickedCell.GetThingList(map))
            {
                if (thing is Building_CommsConsole)
                {
                    AddOptions(pawn, thing, __result);
                    break;
                }
            }
        }

        private static void AddOptions(Pawn pawn, Thing commsConsole, List<FloatMenuOption> options)
        {
            Settings settings = Settings.Current;
            if (!Util.HasEnoughSilver(commsConsole.Map, out int found))
            {
                options.Add(new FloatMenuOption("CallTradeShips.NotEnoughSilver".Translate(found, settings.Cost), null));
                return;
            }

            bool traderShipsInstalled = Settings.IsUsingTraderShipsMod();
            if (traderShipsInstalled && settings.EnableTraderShipsLander)
            {
                options.Add(new FloatMenuOption(GetTraderShipsMenuLabel(settings), delegate
                {
                    Job job = new Job_CallTradeShip(callTradeShip, commsConsole, null, TraderKindEnum.Lander);
                    pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc, true);
                }, MenuOptionPriority.Low));
            }

            if (traderShipsInstalled && !settings.AllowOrbitalTraders_ForTraderShipsMod)
                return;

            foreach (TraderKindDef trader in Settings.GetOrbitalTraderDefs())
            {
                if (!settings.IsTraderEnabled(trader))
                    continue;

                options.Add(new FloatMenuOption(GetMenuLabel(trader, settings), delegate
                {
                    Job job = new Job_CallTradeShip(callTradeShip, commsConsole, trader, TraderKindEnum.Orbital);
                    pawn.jobs.TryTakeOrderedJob(job, JobTag.Misc, true);
                }, MenuOptionPriority.Low));
            }
        }

        private static string GetTraderShipsMenuLabel(Settings settings)
        {
            if (settings.Cost > 0)
                return "CallTradeShips.CallTraderShipCost".Translate(settings.Cost);
            return "CallTradeShips.CallTraderShip".Translate();
        }

        private static string GetMenuLabel(TraderKindDef trader, Settings settings)
        {
            if (settings.Cost > 0)
                return "CallTradeShips.CallWithCost".Translate(trader.LabelCap, settings.Cost);
            return "CallTradeShips.Call".Translate(trader.LabelCap);
        }
    }
}
