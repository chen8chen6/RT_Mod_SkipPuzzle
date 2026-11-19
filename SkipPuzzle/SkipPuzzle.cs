using HarmonyLib;
using Kingmaker.Blueprints.JsonSystem;
using SkipPuzzle.DLC1_Void_Shadows;
using SkipPuzzle.MainCampaign;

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
                new VoidShipShrine(),   //虚空舰教堂
                new EuracV(),           //导航者星站
                new RykadMinoris(),     //小莱卡德
                new ElectrondynamicCenobium(),  //电驱修会

                //Ch2: 
                new Footfall(),         //落脚港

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
