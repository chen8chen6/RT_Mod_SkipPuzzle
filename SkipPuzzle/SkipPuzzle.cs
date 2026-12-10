using HarmonyLib;
using Kingmaker.Blueprints.JsonSystem;

namespace SkipPuzzle
{
    [HarmonyPatch(typeof(BlueprintsCache))]
    internal static class BlueprintsCache_Patches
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
                new DLC1_VoidShadows.VoidShipShrine(),      //虚空舰教堂
                new MainCampaign.EuracV(),                  //导航者星站
                new MainCampaign.RykadMinoris(),            //小莱卡德
                new MainCampaign.ElectrondynamicCenobium(), //电驱修会

                //Ch2: Before Commorragh
                new MainCampaign.Footfall(),                //落脚港
                new Galaxy.Aviorus_DriftingVoidShip(),      //艾维罗斯 - 漂流的虚空舰
                new DLC1_VoidShadows.OfficerDeck(),         //军官甲板
                new MainCampaign.Dargonus(),                //达戈努斯
                new DLC1_VoidShadows.AstropathicChapel(),   //星语者礼拜堂
                new DLC1_VoidShadows.PlasmaDriveChambers(), //等离子驱动室
                new Galaxy.LatotiansPassage_UnidentifiedRuins(),    //拉托什通道 - 无名废墟

                //Ch3: Commorragh
                new MainCampaign.AnatomicalOpera(),         //解剖歌剧院

                //Ch4: Before Dimenisonal Gate
                new DLC3_TheInfiniteMuseion.LostTomb(),     //失落古墓
                new DLC3_TheInfiniteMuseion.Museion(),      //陈列馆(扎尔科夫)
                new DLC3_TheInfiniteMuseion.Tirkuaz4(),     //提库阿兹4号
                new MainCampaign.QuetzaTemer(),             //格扎尔特默
                new MainCampaign.EufratesII(),              //欧夫拉茨二号星
                new MainCampaign.ArkMechanicusHermetico(),  //隐士之舟

                new DLC4_ProcessionalOfTheDamned.SpearOfBaal(),             //巴尔之矛
                new DLC4_ProcessionalOfTheDamned.AeldariFlagShip(),         //艾达灵族旗舰
                new DLC4_ProcessionalOfTheDamned.VoidHound(),               //虚空猎犬号
            };

            foreach (PuzzleHelper helper in helpers)
                helper.SkipPuzzle();

        }
    }

    internal abstract class PuzzleHelper
    {
        public void SkipPuzzle()
        {
            string name = this.GetType().Name;
            string paddedName = name.PadRight(32);
            if (name.Length <= 16)
                paddedName = paddedName.Substring(0, 16);
            else if (name.Length <= 24)
                paddedName = paddedName.Substring(0, 24);

            bool isSucc = false;
            try
            {
                isSucc = SkipPuzzle_impl();
            }
            catch (Exception e)
            {
                Logger.Error("Exception: " + e.ToString());
            }

            if (isSucc)
                Logger.Info($"SkipPuzzle: {paddedName} - Successed");
            else
                Logger.Error($"SkipPuzzle: {paddedName} - Failed");
        }

        protected abstract bool SkipPuzzle_impl();
    }
}
