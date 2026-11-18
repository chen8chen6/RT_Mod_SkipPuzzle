using HarmonyLib;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.ElementsSystem;

namespace SkipPuzzle.MainCampaign
{
    internal class RykadMinoris : PuzzleHelper
    {
        //Location: The UpperWay
        protected override bool SkipPuzzle_impl(ref BlueprintsCache __instance)
        {
            var checkSafe = ResourcesLibrary.TryGetBlueprint<ActionsHolder>(AssetID.ActionHolder.CHECK_SAFE);
            var openSafe = ResourcesLibrary.TryGetBlueprint<ActionsHolder>(AssetID.ActionHolder.OPEN_SAFE);

            if (!BPHelper.HasEnoughActions(checkSafe, 2)
                || !BPHelper.HasEnoughActions(openSafe))
                return false;

            //Open safe when investigating safe
            ActionList solvePuzzle = new ActionList() { Actions = [checkSafe.Actions.Actions[0]] };
            solvePuzzle.Actions = solvePuzzle.Actions.AddRangeToArray(openSafe.Actions.Actions);
            checkSafe.Actions = solvePuzzle;

            return true;
        }

        private class AssetID
        {
            public class ActionHolder
            {
                public const string CHECK_SAFE = "66a5f96589c747aab36f42b412b11dde";    //Puzzle_Start
                public const string OPEN_SAFE = "e977e77fceee467ba3c22cd72b31a8d0";     //Puzzle_OpenSafe
            }
        }
    }
}
