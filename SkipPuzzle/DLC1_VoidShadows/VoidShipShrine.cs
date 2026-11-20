using HarmonyLib;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Area;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.Designers.EventConditionActionSystem.Actions;
using Kingmaker.Designers.EventConditionActionSystem.Conditions;
using Kingmaker.DialogSystem.Blueprints;
using Kingmaker.ElementsSystem;

namespace SkipPuzzle.DLC1_Void_Shadows
{
    internal class VoidShipShrine : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl(ref BlueprintsCache __instance)
        {
            return SkipFuriaPuzzle(ref __instance)
                & SkipReliquaryRiddle();
        }

        /**
        * 原逻辑: 按下按钮后, 激活F.U.R.I.A五个BlueprintScriptZone, 对应五块压力板,
        *         按正确顺序踩上去的话, PuzzleFlag会加一, 否则PuzzleFail加一.
        *         踩上压力板A, 且PuzzleFlag==5时, 播放cutscene PuzzleFinished.
        * 现逻辑: 按下按钮后, 将PuzzleFlag设为5, 播放cutscene PuzzleFinished.
        */
        private bool SkipFuriaPuzzle(ref BlueprintsCache __instance)
        {
            string[] allPlates =
            {
                AssetID.BP_ScriptZone.Plate_F, AssetID.BP_ScriptZone.Plate_U, AssetID.BP_ScriptZone.Plate_R,
                AssetID.BP_ScriptZone.Plate_I, AssetID.BP_ScriptZone.Plate_A,
            };

            bool isSucc = false;
            do
            {
                ActionsHolder button = (ActionsHolder)__instance.Load(AssetID.ActionsHolder.ActiveButton);
                var lastPlate = ResourcesLibrary.TryGetBlueprint<BlueprintScriptZone>(AssetID.BP_ScriptZone.Plate_A);
                if (null == button || null == lastPlate)
                    break;

                //Solve puzzle on button pressed
                var introPuzzle = button.Actions.Actions;
                var checker = (Conditional)lastPlate.EnterActions.Actions[1];
                var solvePuzzle = new ActionList()
                    { Actions = introPuzzle.AddRangeToArray(checker.IfTrue.Actions) };

                if (!BPHelper.SetActions(AssetID.ActionsHolder.ActiveButton, solvePuzzle, ref __instance))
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

        /**
         * 原逻辑: 对话中回答4个问题, 每次答对都会使一个叫ReliquaryRiddle的unlockableFlag加1.
         *        回答最后一个问题后, 如果答案正确, 且ReliquaryRiddle >= 4, 则解开谜题.
         * 现逻辑: 回答最后一个问题后, 无论答案是否正确, 如果ReliquaryRiddle >= 0, 则解开谜题.
         */
        private bool SkipReliquaryRiddle()
        {
            string[] wrongAns = { AssetID.BP_Answer.Duty, AssetID.BP_Answer.Loyalty, AssetID.BP_Answer.Martyrdom };
            BlueprintAnswer Q4RightAns = ResourcesLibrary.TryGetBlueprint<BlueprintAnswer>(AssetID.BP_Answer.Purity);
            BlueprintCue riddleSolved = ResourcesLibrary.TryGetBlueprint<BlueprintCue>(AssetID.BP_Cue.AnswerAllQuestions);
            bool isSucc = false;
            do
            {
                if (null == Q4RightAns || null == riddleSolved)
                    break;

                //Riddle solved when ReliquaryRiddle >= 0
                if (null == riddleSolved.Conditions
                    || !riddleSolved.Conditions.HasConditions)
                    break;

                FlagInRange checker = riddleSolved.Conditions.Conditions[0] as FlagInRange;
                if (null == checker)
                    break;

                checker.MinValue = 0;

                //SolvePuzzle on question 4 answerd, correctly or not
                int cnt = 0;
                foreach (var ansId in wrongAns)
                {
                    var ans = ResourcesLibrary.TryGetBlueprint<BlueprintAnswer>(ansId);
                    if (null == ans)
                        break;

                    ans.NextCue = Q4RightAns.NextCue;
                    ++cnt;
                }
                if (wrongAns.Length != cnt)
                    break;

                isSucc = true;
            } while (false);
            return isSucc;
        }

        private class AssetID
        {
            public class BP_Answer
            {
                public const string Duty        = "b0285d18f98143619c67a7dd93d656f5";
                public const string Purity      = "c897058b29014dc695402429b952ff21";
                public const string Loyalty     = "c3deecd9f5e2428b95c98f5d7a13a096";
                public const string Martyrdom   = "ebd0f08af8b944d89e89265a341ed379";
            }

            public class BP_Cue
            {
                public const string AnswerAllQuestions = "3a527d788cf34cc68b329b8627053044";
            }

            public class ActionsHolder
            {
                public const string ActiveButton = "2b4d102bf4ea4b389808e4433fb3f69d";
            }

            public class BP_ScriptZone
            {
                public const string Plate_F = "eb5495df44b74f508c817856a3a4f560";
                public const string Plate_U = "be9a0406a033498699bb4b53a69e43d1";
                public const string Plate_R = "2a66040d60c24192a18a09a3033fcc54";
                public const string Plate_I = "bb462c6d9079466f84f602188d9c103b";
                public const string Plate_A = "746a1c551d744192a97b2121c0be2e0e";
            }
        }
    }
}
