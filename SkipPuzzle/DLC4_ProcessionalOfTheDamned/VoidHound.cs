using HarmonyLib;
using Kingmaker.Designers.EventConditionActionSystem.Actions;
using Kingmaker.ElementsSystem;

namespace SkipPuzzle.DLC4_ProcessionalOfTheDamned
{
    internal class VoidHound : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl()
        {
            return SkipBookShelf();
        }

        private static bool SkipBookShelf()
        {

            var showBark = ShowBark();
            var showStash = ShowStash();
            if (null == showBark || null == showStash)
                return false;

            var solvePuzzle = new ActionList()
                { Actions = showBark.AddRangeToArray(showStash) };

            return BPHelper.SetActions(AssetID.ActionsHolder.SHELF_1, solvePuzzle)
                && BPHelper.SetActions(AssetID.ActionsHolder.SHELF_2, solvePuzzle)
                && BPHelper.SetActions(AssetID.ActionsHolder.SHELF_3, solvePuzzle)
                && BPHelper.SetActions(AssetID.ActionsHolder.SHELF_4, solvePuzzle);
        }

        private static GameAction[] ShowBark()
        {

            var checker_ShelfFull = BPHelper.GetChecker(AssetID.ActionsHolder.CLOSE_SHELF, 0);
            if (!BPHelper.HasEnoughActions(checker_ShelfFull?.IfTrue, 1))
                return null;

            var checker_CheckFlag = checker_ShelfFull.IfTrue.Actions[0] as Conditional;
            var showBark = checker_CheckFlag?.IfTrue;
            if (null == showBark)
                return null;

            return showBark.Actions;
        }

        private static GameAction[] ShowStash()
        {

            var checker_ShelfFull = BPHelper.GetChecker(AssetID.ActionsHolder.CHECK_SHELF, 0);
            if (!BPHelper.HasEnoughActions(checker_ShelfFull?.IfTrue, 1))
                return null;

            var checker_CheckFlag = checker_ShelfFull.IfTrue.Actions[0] as Conditional;
            var showStash = checker_CheckFlag?.IfTrue;
            if (null == showStash)
                return null;

            return showStash.Actions;
        }

        private class AssetID
        {
            public class ActionsHolder
            {
                public const string SHELF_1         = "4317ac6fd81945f9adaa15cc5d0b394c";   //CH_Bookshelf_01_AH
                public const string SHELF_2         = "cf17ba1ad5354163bb9a41bf4e61ba24";   //CH_Bookshelf_02_AH
                public const string SHELF_3         = "9210a0a249934c858e0e65329f0eadf6";   //CH_Bookshelf_03_AH
                public const string SHELF_4         = "5c5303ddc3f44048aeb7d22cabd65f1c";   //CH_Bookshelf_04_AH
                public const string CHECK_SHELF     = "87a06e2c86d44b81a80248b1144f5b2e";   //CH_BookSellCheck_AH
                public const string CLOSE_SHELF     = "e80530062a954af78d00dd1c9ca56738";   //CH_CloseBookSell_AH
            }
        }
    }
}
