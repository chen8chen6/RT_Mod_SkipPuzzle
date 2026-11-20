using HarmonyLib;
using Kingmaker.Blueprints.JsonSystem;

namespace SkipPuzzle
{
    [HarmonyPatch(typeof(BlueprintsCache))]
    static class BlueprintsCache_Patches
    {
        public static bool loaded = false;

        [HarmonyPatch(nameof(BlueprintsCache.Init)), HarmonyPostfix]
        public static void Postfix(ref BlueprintsCache __instance)
        {
            if (loaded) return;
            loaded = true;

            var helpers = new PuzzleHelper[]
            {
                //Main Campaign
                //Ch1: Before escaping from Rykad
                new DLC1_Void_Shadows.VoidShipShrine(),     //虚空舰教堂
                new MainCampaign.EuracV(),                  //导航者星站
                new MainCampaign.RykadMinoris(),            //小莱卡德
                new MainCampaign.ElectrondynamicCenobium(), //电驱修会

                //Ch2: 
                new MainCampaign.Footfall(),                //落脚港
                new Galaxy.Aviorus_DriftingVoidShip(),      //艾维罗斯 - 漂流的虚空舰

            };

            foreach (PuzzleHelper helper in helpers)
                helper.SkipPuzzle(ref __instance);

        }
    }

    internal abstract class PuzzleHelper
    {
        public void SkipPuzzle(ref BlueprintsCache __instance)
        {
            Logger.Info($"SkipPuzzle: {this.GetType().Name}");
            bool isSucc = SkipPuzzle_impl(ref __instance);

            if (isSucc)
                Logger.Info($"SkipPuzzle: {this.GetType().Name} successed");
            else
                Logger.Error($"SkipPuzzle: {this.GetType().Name} failed");
        }

        protected abstract bool SkipPuzzle_impl(ref BlueprintsCache __instance);
    }
}
