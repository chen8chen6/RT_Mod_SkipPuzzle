using Kingmaker.Blueprints;
using Kingmaker.DialogSystem.Blueprints;

namespace SkipPuzzle.DLC4_ProcessionalOfTheDamned
{
    internal class SpearOfBaal : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl()
        {
            const string PSW_LIST = "59af3b868d9144e6b44223938e477ba7"; //BP_AnswersList
            const string RIGHT_PSW = "40da77a2778b4fa883861f8924994b00"; //BP_Answer

            //Show right psw
            var rightPsw = ResourcesLibrary.TryGetBlueprint<BlueprintAnswer>(RIGHT_PSW);
            if (null == rightPsw)
                return false;
            BPHelper.SetCheckerAlwaysReturnTrue(rightPsw.ShowConditions);

            //Hide wrong psw
            return BPHelper.HideAnswers(PSW_LIST, [1, 2, 3]);
        }

    }
}
