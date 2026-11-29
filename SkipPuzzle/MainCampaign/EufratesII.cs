using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Area;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.ElementsSystem;

namespace SkipPuzzle.MainCampaign
{
    internal class EufratesII : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl(ref BlueprintsCache __instance)
        {
            const string WARP_LABYRINTH_ENTRY = "840c88f799274ddaaf64eb80253375e6";   //LavaPartWarpPondLabyrinth
            var entry = ResourcesLibrary.TryGetBlueprint<BlueprintScriptZone>(WARP_LABYRINTH_ENTRY);
            if (null == entry) return false;

            entry.EnterActions = new ActionList() { };
            return true;
        }
    }
}
