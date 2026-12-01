using HarmonyLib;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Area;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.Designers.EventConditionActionSystem.Actions;
using Kingmaker.ElementsSystem;

namespace SkipPuzzle.DLC1_VoidShadows
{
    internal class VoidShipShrine : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl(ref BlueprintsCache __instance)
        {
            return SkipFuriaPuzzle(ref __instance)
                & SkipReliquaryRiddle();
        }

        private static bool SkipFuriaPuzzle(ref BlueprintsCache __instance)
        {
            string[] allPlates =
            {
                AssetID.BP_ScriptZone.PLATE_F, AssetID.BP_ScriptZone.PLATE_U, AssetID.BP_ScriptZone.PLATE_R,
                AssetID.BP_ScriptZone.PLATE_I, AssetID.BP_ScriptZone.PLATE_A,
            };

            bool isSucc = false;
            do
            {
                ActionsHolder button = (ActionsHolder)__instance.Load(AssetID.ActionsHolder.ACTIVE_BTN);
                var lastPlate = ResourcesLibrary.TryGetBlueprint<BlueprintScriptZone>(AssetID.BP_ScriptZone.PLATE_A);
                if (null == button
                    || !BPHelper.HasEnoughActions(button)
                    || null == lastPlate
                    || !BPHelper.HasEnoughActions(lastPlate.EnterActions, 2)
                    || lastPlate.EnterActions.Actions[1] is not Conditional checker
                    || !BPHelper.HasEnoughActions(checker.IfTrue))
                    break;

                //Solve puzzle on button pressed
                var introPuzzle = button.Actions.Actions;
                var solvePuzzle = new ActionList()
                    { Actions = introPuzzle.AddRangeToArray(checker.IfTrue.Actions) };

                if (!BPHelper.SetActions(AssetID.ActionsHolder.ACTIVE_BTN, solvePuzzle, ref __instance))
                    break;

                //Clear FURIA's EnterActions
                int cnt = 0;
                foreach (var plateId in allPlates)
                {
                    var plate = ResourcesLibrary.TryGetBlueprint<BlueprintScriptZone>(plateId);
                    if (null == plate)
                        break;

                    plate.EnterActions = null;
                    ++cnt;
                }
                if (allPlates.Length != cnt)
                    break;

                isSucc = true;
            } while (false);

            return isSucc;
        }

        private static bool SkipReliquaryRiddle()
        {
            return BPHelper.HideAnswers(AssetID.BP_AnswerList.Q1, [0, 2, 3])
                && BPHelper.HideAnswers(AssetID.BP_AnswerList.Q2, [0, 1, 2])
                && BPHelper.HideAnswers(AssetID.BP_AnswerList.Q3, [0, 2, 3])
                && BPHelper.HideAnswers(AssetID.BP_AnswerList.Q4, [0, 2, 3]);
        }

        private class AssetID
        {
            public class BP_AnswerList
            {
                public const string Q1 = "9a24f21998524aab999cd42be44c8531";
                public const string Q2 = "879e53297bf443ffa08c1dd42c09572d";
                public const string Q3 = "7a2ad6573e714b1fad9ea7cf2463259b";
                public const string Q4 = "874c819acb7744018686870e195f5d36";
            }

            public class ActionsHolder
            {
                public const string ACTIVE_BTN = "2b4d102bf4ea4b389808e4433fb3f69d";    //Button_CheckPassedActions
            }

            public class BP_ScriptZone
            {
                public const string PLATE_F = "eb5495df44b74f508c817856a3a4f560";
                public const string PLATE_U = "be9a0406a033498699bb4b53a69e43d1";
                public const string PLATE_R = "2a66040d60c24192a18a09a3033fcc54";
                public const string PLATE_I = "bb462c6d9079466f84f602188d9c103b";
                public const string PLATE_A = "746a1c551d744192a97b2121c0be2e0e";
            }
        }
    }
}
