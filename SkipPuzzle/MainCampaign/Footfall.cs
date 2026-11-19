using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.ElementsSystem;

namespace SkipPuzzle.MainCampaign
{
    internal class Footfall : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl(ref BlueprintsCache __instance)
        {
            ActionList solvePuzzle = new ActionList() { Actions = new GameAction[]
            {
                BPHelper.Action_UnlockFlag(AssetID.Flag.A_PRESSED, 0),
                BPHelper.Action_UnlockFlag(AssetID.Flag.B_PRESSED, 0),
                BPHelper.Action_UnlockFlag(AssetID.Flag.C_PRESSED, 0),
                BPHelper.Action_UnlockFlag(AssetID.Flag.D_PRESSED, 0),
                BPHelper.Action_LockFlag(AssetID.Flag.WRONG_SEQUENCE),
            } };

            //check if ActionList abailable
            foreach (var act in solvePuzzle.Actions)
            {
                if (null == act) return false;
            }

            //Solve puzzle on any button pressed
            return BPHelper.SetActions(ALL_BUTTONS, solvePuzzle, ref __instance);
        }

        private static string[] ALL_BUTTONS =
        {
            AssetID.ActionsHolder.BUTTON_A,
            AssetID.ActionsHolder.BUTTON_B,
            AssetID.ActionsHolder.BUTTON_C,
            AssetID.ActionsHolder.BUTTON_D,
        };

        private class AssetID
        {
            public class ActionsHolder
            {
                public const string BUTTON_A = "cb12ae2838fb4a26bef25c3e74d1c2a8";//Button_A_CheckPassedActions
                public const string BUTTON_B = "4fb0d3dc2fa846309d49e0be297a606a";//Button_B_CheckPassedActions
                public const string BUTTON_C = "aaebbc1cb93442bfa0112cd65f1d3aac";//Button_C_CheckPassedActions
                public const string BUTTON_D = "d4baab213be04030a8ef435e3b8d69b6";//Button_D_CheckPassedActions
            }

            public class Flag
            {
                public const string A_PRESSED = "de77ecb43b2b40fc931ed5c774ab7785";//Footfall_Dock_Door_A
                public const string B_PRESSED = "b9461f43cdf14c4abe7c72111e73c9ae";//Footfall_Dock_Door_B
                public const string C_PRESSED = "3e92c5a233f64093b6acce43777e80ef";//Footfall_Dock_Door_C
                public const string D_PRESSED = "5e013b359bd6486bad8ee5bddad9c687";//Footfall_Dock_Door_D
                public const string WRONG_SEQUENCE = "0c31c3fd79664d178e6d217d4176f3fb";//Footfall_Dock_Door_False

            }
        }
    }
}
