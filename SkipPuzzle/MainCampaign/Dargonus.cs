using Kingmaker.Blueprints.JsonSystem;

namespace SkipPuzzle.MainCampaign
{
    internal class Dargonus : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl(ref BlueprintsCache __instance)
        {
            return BPHelper.HideAnswers(AssetID.BP_ANSWER_LIST.WINE_LIST, [0, 1])
                && BPHelper.HideAnswers(AssetID.BP_ANSWER_LIST.BOOK_LIST, [1, 2, 3, 4])
                && BPHelper.HideAnswers(AssetID.BP_ANSWER_LIST.MUSIC_LIST, [1, 2]);
        }

        private class AssetID
        {
            public class BP_ANSWER_LIST
            {
                public const string WINE_LIST = "4a8e013c013148b4bfd91d63cd24feaf";
                public const string BOOK_LIST = "4925712218814e07b413db68883d6734";
                public const string MUSIC_LIST = "5c0f0e1f2c8e442d8fb73b1e6e29b891";
            }
        }
    }
}
