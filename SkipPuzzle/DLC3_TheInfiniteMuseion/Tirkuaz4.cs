using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.ElementsSystem;

namespace SkipPuzzle.DLC3_TheInfiniteMuseion
{
    internal class Tirkuaz4 : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl(ref BlueprintsCache __instance)
        {
            ActionList solvePuzzle = new()
                { Actions = [BPHelper.Action_UnlockFlag(AssetID.Flag.PRESSURE, 9)] };

            return (null != solvePuzzle.Actions[0])
                && BPHelper.SetActions(AssetID.ActionsHolder.VALVE_1, solvePuzzle, ref __instance)
                && BPHelper.SetActions(AssetID.ActionsHolder.VALVE_2, solvePuzzle, ref __instance)
                && BPHelper.SetActions(AssetID.ActionsHolder.VALVE_3, solvePuzzle, ref __instance);
        }

        private class AssetID
        {
            public class ActionsHolder
            {
                public const string VALVE_1 = "8c1a8e62c3af4161a785e276034751dd";    //OP_Puzzle_Button
                public const string VALVE_2 = "f51b2e0149054956a691d538220e4ace";    //OP_Puzzle_Button2
                public const string VALVE_3 = "4991e7ffdb2e427f91e8be5e458c5eda";    //OP_Puzzle_Button3
            }

            public class Flag
            {
                public const string PRESSURE = "7669910cd14f460bb21a97bc08ab65e1";//DLC3_OP_PuzzlePressure_UF
            }
        }
    }
}
