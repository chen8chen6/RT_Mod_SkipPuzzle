using Kingmaker.Blueprints.JsonSystem;

namespace SkipPuzzle.MainCampaign
{
    internal class ElectrondynamicCenobium : PuzzleHelper
    {
        //First Galvanic Hymm
        protected override bool SkipPuzzle_impl(ref BlueprintsCache __instance)
        {
            return BPHelper.HideAnswers(AssetID.BP_AnswerList.Q1, [1, 3, 4, 5])
                && BPHelper.HideAnswers(AssetID.BP_AnswerList.Q2, [0, 1, 2, 3])
                && BPHelper.HideAnswers(AssetID.BP_AnswerList.Q3, [0, 1, 2, 4]);
        }

        private class AssetID
        {
            public class BP_AnswerList
            {
                public const string Q1 = "fb55f8d57c274aeba86abe1472612970";
                public const string Q2 = "f288d731d60e4303b0ccc2444b06c1d3";
                public const string Q3 = "18a06901f41b4c619e521bdbe50c254e";
            }
        }
    }
}
