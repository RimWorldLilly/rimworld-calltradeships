using RimWorld;
using Verse;

namespace CallTradeShips
{
    internal static class Util
    {
        public static bool HasEnoughSilver(Map map, out int found)
        {
            found = 0;
            int required = Settings.Current.Cost;

            if (required == 0)
                return true;

            foreach (Thing thing in TradeUtility.AllLaunchableThingsForTrade(map))
            {
                if (thing.def == ThingDefOf.Silver)
                {
                    found += thing.stackCount;
                    if (found >= required)
                        return true;
                }
            }

            return false;
        }
    }
}
