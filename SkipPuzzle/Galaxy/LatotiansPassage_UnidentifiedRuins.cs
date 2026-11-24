using Code.GameCore.Editor.Blueprints.BlueprintUnitEditorChecker;
using HarmonyLib;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.Designers.EventConditionActionSystem.Actions;
using Kingmaker.ElementsSystem;

namespace SkipPuzzle.Galaxy
{
    internal class LatotiansPassage_UnidentifiedRuins : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl(ref BlueprintsCache __instance)
        {
            bool isSucc = false;

            do
            {
                //Get checkers
                var checkerPentagram = BPHelper.GetChecker(AssetID.ActionsHolder.CHECK_PAINTING, 0, ref __instance);
                var checkerXenosChest = BPHelper.GetChecker(AssetID.ActionsHolder.CHECK_XENOS_CHEST, 0, ref __instance);
                if (null == checkerPentagram
                    || !BPHelper.HasEnoughActions(checkerPentagram.IfTrue)
                    || !BPHelper.HasEnoughActions(checkerPentagram.IfFalse)
                    || null == checkerXenosChest
                    || !BPHelper.HasEnoughActions(checkerXenosChest.IfTrue))
                    break;

                if (checkerPentagram.IfFalse.Actions[0] is not Conditional checkerTriangle)
                    break;

                //Build solvePuzzle ActionsList
                var checkPaint1Solved = checkerPentagram.IfTrue.Actions[0];
                var checkPaint2Solved = checkerTriangle.IfTrue.Actions[0];
                ActionList solvePuzzle = new() { Actions = [checkPaint1Solved, checkPaint2Solved] };

                //Solve puzzle on central pillar interacted
                var centralPillar = ResourcesLibrary.TryGetBlueprint<ActionsHolder>(AssetID.ActionsHolder.CENTRAL_PILLAR);
                if (!BPHelper.HasEnoughActions(centralPillar))
                    break;

                centralPillar.Actions.Actions = centralPillar.Actions.Actions.AddRangeToArray(solvePuzzle.Actions);

                //Show stash on skull eye basement interacted
                BPHelper.SetCheckerAlwaysReturnTrue(checkerXenosChest);

                isSucc = true;

            } while (false);
            return isSucc;
        }

        private class AssetID
        {
            public class ActionsHolder
            {
                public const string CENTRAL_PILLAR = "46b781dc58d44e3ea543dfe34e854213";       //Initial_CheckPassedActions
                public const string CHECK_PAINTING = "b2660c63fd614503b97376b1cea57dc3";       //CheckPuzzleCompleted
                public const string CHECK_XENOS_CHEST = "4d59dcdd496d4a71ad647d8715367e29";    //PutFinalCrystall
            }
        }
    }
}
