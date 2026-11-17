using Kingmaker.Blueprints;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.Designers.EventConditionActionSystem.Conditions;
using Kingmaker.DialogSystem.Blueprints;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkipPuzzle.DLC1_Into_Void
{
    internal class VoidShipShrine : PuzzleHelper
    {
        public override void SkipPuzzle(ref BlueprintsCache __instance)
        {
            SkipHammerPuzzle(); //Unquenchable Fury (Power hammer)
            SkipReliquaryRiddle(ref __instance);
        }

        private void SkipHammerPuzzle() { }     //TODO: 未完成

        /**
         * 原逻辑: 对话中回答4个问题, 每次答对都会使一个叫ReliquaryRiddle的unlockableFlag加1.
         *        回答最后一个问题后, 如果答案正确, 且ReliquaryRiddle >= 4, 则解开谜题.
         * 现逻辑: 回答最后一个问题后, 无论答案是否正确, 如果ReliquaryRiddle >= 0, 则解开谜题.
         */
        private void SkipReliquaryRiddle(ref BlueprintsCache __instance)
        {
            //Riddle solved when ReliquaryRiddle >= 0
            BlueprintCue riddleSolved = ResourcesLibrary.TryGetBlueprint<BlueprintCue>(AssetID.BP_Cue.RiddleSolved);
            FlagInRange checker = riddleSolved?.Conditions?.Conditions[0] as FlagInRange;
            if (null == checker)
            {
                //log error
                return;
            }
            checker.MinValue = 0;

            //No need to answer Q4 correctly
            BlueprintAnswer Q4RightAns = ResourcesLibrary.TryGetBlueprint<BlueprintAnswer>(AssetID.BlueprintAnswer.Q4_RightAns);
            if (null == Q4RightAns)
            {
                return;
            }

            foreach (var ansId in AssetID.BlueprintAnswer.Question4_WrongAnswers)
            {
                var ans = ResourcesLibrary.TryGetBlueprint<BlueprintAnswer>(ansId);
                if (null == ans)
                {
                    return;
                }
                ans.NextCue = Q4RightAns.NextCue;
            }

        }

        private class AssetID
        {
            public class BlueprintAnswer
            {
                public static string[] Question4_WrongAnswers =
                {
                    "b0285d18f98143619c67a7dd93d656f5", //Duty
                    "c3deecd9f5e2428b95c98f5d7a13a096", //Loyalty
                    "ebd0f08af8b944d89e89265a341ed379", //Martyrdom
                };
                public const string Q4_RightAns = "c897058b29014dc695402429b952ff21"; //Purity

            }

            public class BP_Cue
            {
                public const string RiddleSolved = "3a527d788cf34cc68b329b8627053044";
            }



        }
    }
}
