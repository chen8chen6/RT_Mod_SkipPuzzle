using Kingmaker.Blueprints;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.DialogSystem.Blueprints;

namespace SkipPuzzle.MainCampaign
{
    internal class ElectrondynamicCenobium : PuzzleHelper
    {
        //First Galvanic Hymm
        protected override bool SkipPuzzle_impl(ref BlueprintsCache __instance)
        {
            //Set First Galvanic Hymm checker always return true
            BlueprintCue reward = ResourcesLibrary.TryGetBlueprint<BlueprintCue>(AssetID.BP_Cue.GITF_TO_ENLIGHTENED);
            if (null == reward)
                return false;

            BPHelper.SetCheckerAlwaysReturnTrue(reward.Conditions);

            //Solve puzzle on any answer chosen
            var rightAns = ResourcesLibrary.TryGetBlueprint<BlueprintAnswer>(RIGHT_ANS);
            if (null == rightAns)
                return false;

            foreach (var ansId in WRONG_ANS)
            {
                var wrongAns = ResourcesLibrary.TryGetBlueprint<BlueprintAnswer>(ansId);
                if (null == wrongAns)
                    return false;
                wrongAns.NextCue = rightAns.NextCue;
            }

            return true;
        }

        private const string RIGHT_ANS = AssetID.BP_Answer.IMMOTAL_REASON;

        private readonly string[] WRONG_ANS =
        {
            AssetID.BP_Answer.MEMORY_OF_AGE,
            AssetID.BP_Answer.FAULTLESS_SOUL,
            AssetID.BP_Answer.MOTAL_BODY,
            AssetID.BP_Answer.BLESSED_FAITH,
            AssetID.BP_Answer.INTERRUPT_PRAYER,
        };

        private class AssetID
        {
            public class BP_Answer
            {
                public const string MEMORY_OF_AGE = "8fcaddf6732043e7a8a87f06d8104f58";
                public const string FAULTLESS_SOUL = "2aacba1b028c4d1b9095e349bfab2684";
                public const string MOTAL_BODY = "c81a2004247b4dfc90981191a5c8834e";
                public const string IMMOTAL_REASON = "69fa6777803647918036e7b71671409e";
                public const string BLESSED_FAITH = "e87d4dc9009f4962bf77f6462d756907";
                public const string INTERRUPT_PRAYER = "65db4e47738440e490f26605d5ab3a9b";
            }

            public class BP_Cue
            {
                public const string GITF_TO_ENLIGHTENED = "e29bc94b304248f79474d3421649c280";
            }
        }
    }
}
