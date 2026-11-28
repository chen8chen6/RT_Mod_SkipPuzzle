using Kingmaker.AreaLogic.Etudes;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.Designers.EventConditionActionSystem.Events;

namespace SkipPuzzle.DLC3_TheInfiniteMuseion
{
    internal class Museion : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl(ref BlueprintsCache __instance)
        {
            return SkipDeathWatchPuzzle()
                && SkipKriegPuzzle(ref __instance);
        }

        //HardLight lab
        private static bool SkipDeathWatchPuzzle()
        {
            //Hide answer which kills Death Watch
            if (!BPHelper.HideAnswers(AssetID.BP_AnswerList.HARD_LIGHT_CONSOLE, [2]))
                return false;

            //Set puzzle checkers always return true
            string[] puzzleEtudes = { AssetID.Etude.HL_PUZZLE_A, AssetID.Etude.HL_PUZZLE_B, AssetID.Etude.HL_PUZZLE_C };
            foreach (var etudeID in puzzleEtudes)
            {
                if (!SetPuzzleCheckerAlwaysReturnTrue(etudeID))
                    return false;
            }

            return true;
        }

        private static bool SetPuzzleCheckerAlwaysReturnTrue(string etudeID)
        {
            bool isSucc = false;
            do
            {
                var etude = ResourcesLibrary.TryGetBlueprint<BlueprintEtude>(etudeID);
                if (null == etude
                    || null == etude.ComponentsArray
                    || etude.ComponentsArray.Length < 2)
                    break;

                //Set succTrig
                if (etude.ComponentsArray[0] is not EtudePlayTrigger succTrig)
                    break;
                BPHelper.SetCheckerAlwaysReturnTrue(succTrig.Conditions);

                //Set failTrig
                if (etude.ComponentsArray[1] is not EtudePlayTrigger failTrig)
                    break;
                BPHelper.SetCheckerAlwaysReturnFalse(failTrig.Conditions);

                isSucc = true;

            } while (false);
            return isSucc;
        }

        private bool SkipKriegPuzzle(ref BlueprintsCache __instance)
        {
            var checker = BPHelper.GetChecker(AssetID.ActionsHolder.KRIEG_CHECKER, 0, ref __instance);
            BPHelper.SetCheckerAlwaysReturnTrue(checker);

            return (null != checker);
        }

        private class AssetID
        {
            public class Etude
            {
                public const string HL_PUZZLE_A = "6b9fd4ba35bc48edb1065df84a68da2d";       //HLab_Puzzle_A
                public const string HL_PUZZLE_B = "03af169942bb478ea25e388fd667501f";       //HLab_Puzzle_B
                public const string HL_PUZZLE_C = "71172b58e27f435ea1a790d29edaf324";       //HLab_Puzzle_C
            }

            public class BP_AnswerList
            {
                public const string HARD_LIGHT_CONSOLE = "4f38a65634014da08a3279f9e6948643";
            }

            public class ActionsHolder
            {
                public const string KRIEG_CHECKER = "928544b3c6d1462a939acc67432a7767";     //Exhibition_Puzzle_Check_Actions
            }
        }

    }
}

