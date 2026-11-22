using Kingmaker.Blueprints.JsonSystem;

namespace SkipPuzzle.DLC1_VoidShadows
{
    internal class OfficerDeck : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl(ref BlueprintsCache __instance)
        {
            const string CHECK_SKULL_EYES = "0a88eddbdde7411187df48abb1f814c1";     //OfficerDeck_Puzzle_ChangeStates
            var checker = BPHelper.GetChecker(CHECK_SKULL_EYES, 8, ref __instance);
            BPHelper.SetCheckerAlwaysReturnTrue(checker);
            return null != checker;
        }
    }
}
