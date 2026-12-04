using HarmonyLib;
using Kingmaker.ElementsSystem;

namespace SkipPuzzle.DLC1_VoidShadows
{
    internal class PlasmaDriveChambers : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl()
        {
            var checker = BPHelper.GetChecker(AssetID.ActionsHolder.CALL_ELEVATOR, 0);
            if (null == checker || !BPHelper.HasEnoughActions(checker.IfFalse))
                return false;

            //Set servitor flags
            var setFlag = new GameAction[]
            {
                BPHelper.Action_UnlockFlag(AssetID.Flag.SERVITOR_0, 1),
                BPHelper.Action_UnlockFlag(AssetID.Flag.SERVITOR_1, 1),
                BPHelper.Action_UnlockFlag(AssetID.Flag.SERVITOR_2, 1),
            };
            if (BPHelper.HasNullActions(setFlag))
                return false;

            //Solve puzzle on calling elevator
            var solvePuzzle = new ActionList() { Actions = setFlag.AddRangeToArray(checker.IfFalse.Actions) };
            return BPHelper.SetActions(AssetID.ActionsHolder.CALL_ELEVATOR, solvePuzzle);
        }

        private class AssetID
        {
            public class ActionsHolder
            {
                public const string CALL_ELEVATOR = "7ecae3245870442aae47e78e667d1fc1"; //Call_Elevator_CheckPassedActions1

            }

            public class Flag
            {
                public const string SERVITOR_0 = "16e8e5fe253045888281522a4a58d919";    //RotateServitor_state
                public const string SERVITOR_1 = "a2ecf175e404467c9d7a38a629d9db84";    //RotateServitor_1State
                public const string SERVITOR_2 = "3d75354d257144efae33f1734bfcdf3f";    //RotateServitor_2State

            }
        }
    }
}
