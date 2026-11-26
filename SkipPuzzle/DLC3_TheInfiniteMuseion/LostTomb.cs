using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.ElementsSystem;

namespace SkipPuzzle.DLC3_TheInfiniteMuseion
{
    internal class LostTomb : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl(ref BlueprintsCache __instance)
        {
            ActionList solvePuzzle = new()
            {
                Actions = [
                    BPHelper.Action_UnlockFlag(AssetID.Flag.PUZZLE_1, 3),
                    BPHelper.Action_UnlockFlag(AssetID.Flag.PUZZLE_2, 3),
                    BPHelper.Action_UnlockFlag(AssetID.Flag.PUZZLE_3, 3),
                ]
            };

            foreach (var act in solvePuzzle.Actions)
            {
                if (null == act) return false;
            }

            //Solve puzzle on console interacted
            return BPHelper.SetActions(AssetID.ActionsHolder.START_PUZZLE, solvePuzzle, ref __instance);
        }

        private class AssetID
        {
            public class Flag
            {
                public const string PUZZLE_1 = "a6094d165e8c452a86126ca2f021aca4";      //DW_FT_Valve_Puzzle_1
                public const string PUZZLE_2 = "23e3562cee5046dd997cb24f390c3933";      //DW_FT_Valve_Puzzle_2
                public const string PUZZLE_3 = "bf37535172124ad8abbff6badb5705b6";      //DW_FT_Valve_Puzzle_3
            }

            public class ActionsHolder
            {
                public const string START_PUZZLE = "1bc458da9dcb42e980d1f0613c4d4ce6";  //DW_FT_StartThePuzzle_AH
            }
        }
    }
}
