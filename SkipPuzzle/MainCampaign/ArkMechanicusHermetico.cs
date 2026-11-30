using Kingmaker.Blueprints;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.Designers.EventConditionActionSystem.Actions;
using Kingmaker.DialogSystem.Blueprints;

namespace SkipPuzzle.MainCampaign
{
    internal class ArkMechanicusHermetico : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl(ref BlueprintsCache __instance)
        {
            var cue_toObsev = ResourcesLibrary.TryGetBlueprint<BlueprintCue>(AssetID.BP_Cue.TO_OBSERV);
            if (null == cue_toObsev || !BPHelper.HasEnoughActions(cue_toObsev.OnShow, 3))
                return false;

            var checker = cue_toObsev.OnShow.Actions[2] as Conditional;
            if (null == checker) return false;

            //Know the right order to start lift right after finishing talk with chief
            BPHelper.SetCheckerAlwaysReturnTrue(checker);

            //Hide wrong answers
            return BPHelper.HideAnswers(AssetID.BP_AnswerList.Q1, [1, 3])
                && BPHelper.HideAnswers(AssetID.BP_AnswerList.Q2, [1, 2])
                && BPHelper.HideAnswers(AssetID.BP_AnswerList.Q3, [0, 1]);
        }

        private class AssetID
        {
            public class BP_Cue
            {
                public const string TO_OBSERV = "312c8c6d97ee4624b17c7d3a63838c2a"; //别异想天开了，你们这些鬼魂是进不去的...
            }

            public class BP_AnswerList
            {
                public const string Q1 = "13beafa9c67b44e38211d91084872729";
                public const string Q2 = "a7ffee43071448fdb80866fce3db4054";
                public const string Q3 = "1cbd243e71d54198ab80cc3d1411874e";
            }
        }
    }
}
