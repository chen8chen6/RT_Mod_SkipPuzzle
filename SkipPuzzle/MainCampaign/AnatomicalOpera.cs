using Kingmaker.Blueprints;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.ElementsSystem;

namespace SkipPuzzle.MainCampaign
{
    internal class AnatomicalOpera : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl(ref BlueprintsCache __instance)
        {


            //The default value for ABC is 101, we only need to press btn_ca once to pull down all cage bridge
            var btn_ca = ResourcesLibrary.TryGetBlueprint<ActionsHolder>(AssetID.ActionsHolder.BTN_CA);
            if (null == btn_ca) return false;

            //Set all btns to btn_ca
            return BPHelper.SetActions(AssetID.ActionsHolder.BTN_AB, btn_ca.Actions, ref __instance)
                && BPHelper.SetActions(AssetID.ActionsHolder.BTN_BC, btn_ca.Actions, ref __instance);
        }

        private class AssetID
        {
            public class ActionsHolder
            {
                public const string BTN_AB = "22805404f784454f907be4937238b5b1";    //LabDoor2ControllerAB
                public const string BTN_BC = "4df2b7b042184b94822ae94a35ccdfb8";    //LabDoor2ControllerBC
                public const string BTN_CA = "1edb33e7a9994c6496fdc6b0e2b29b34";    //LabDoor2ControllerCA
            }
        }
    }
}
