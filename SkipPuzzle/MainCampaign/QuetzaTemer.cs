using HarmonyLib;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.Designers.EventConditionActionSystem.Actions;
using Kingmaker.DialogSystem.Blueprints;
using Kingmaker.ElementsSystem;

namespace SkipPuzzle.MainCampaign
{
    internal class QuetzaTemer : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl(ref BlueprintsCache __instance)
        {
            return MeetWinterscale(ref __instance)
                && TravelToVallige(ref __instance);
        }

        private static bool MeetWinterscale(ref BlueprintsCache __instance)
        {
            var talkEnd = ResourcesLibrary.TryGetBlueprint<BlueprintCue>(AssetID.BP_Cue.FLAGSHIP_TALK_END);
            var tp = BPHelper.Action_TeleportParty(AssetID.BP_AreaEnterPoint.MEETING_EAST);
            var selectParty = SelectParty();
            if (null == talkEnd || null == tp || null == selectParty)
                return false;

            talkEnd.OnShow = new ActionList() { Actions = new GameAction[] { selectParty } };
            talkEnd.OnStop = new ActionList() { Actions = new GameAction[] { tp } };
            return true;
        }

        private static Conditional SelectParty()
        {
            //TODO: 自己new出来showPartySelection不生效, 为什么?
            const string CUE_BRING_YRLIET = "140b57ab99424b918dd4614e61ae4389";

            var bringYrliet = ResourcesLibrary.TryGetBlueprint<BlueprintCue>(CUE_BRING_YRLIET);
            if (!BPHelper.HasEnoughActions(bringYrliet?.OnStop, 3))
                return null;

            return bringYrliet.OnStop.Actions[2] as Conditional;
        }

        private static bool TravelToVallige(ref BlueprintsCache __instance)
        {
            GameAction[] travelThroughForest = new GameAction[]
            {
                    BPHelper.Action_UnlockFlag(AssetID.Flag.FIND_CORPSE, 1),
                    BPHelper.Action_AddItemToPlayer(AssetID.Item.BAYONET_CHAIN_KNIFE),
                    BPHelper.Action_AddItemToPlayer(AssetID.Item.TEMPESTUS_CARAPACE_ELITE_BACKPACK),
                    BPHelper.Action_AddItemToPlayer(AssetID.Item.ARCH_MILITAN_HOOD),
                    BPHelper.Action_AddItemToPlayer(AssetID.Item.STUPOR),
                    BPHelper.Action_TeleportParty(AssetID.BP_AreaEnterPoint.VILLAGE_SOUTH),
            };

            foreach (var act in travelThroughForest)
            {
                if (null == act) return false;
            }

            //Teleport to village on talk finished
            var cue = ResourcesLibrary.TryGetBlueprint<BlueprintCue>(AssetID.BP_Cue.MEETING_TALK_END);
            if (null == cue || !BPHelper.HasEnoughActions(cue.OnStop))
                return false;

            cue.OnStop.Actions = cue.OnStop.Actions.AddRangeToArray(travelThroughForest);
            return true;
        }


        private class AssetID
        {
            public class BP_Cue
            {
                public const string FLAGSHIP_TALK_END   = "3cc1cfbb7b374c8fb8c9e2d05233ff21";   //音阵大师雷鸣般的声音沉寂下来，机魂终止了两大王朝旗舰之间的通讯
                public const string MEETING_TALK_END    = "63be01b9da1e4d6caeb4373aedd4dfe0";   //“那你还在等什么呢，新来的？我在这座森林里游荡了三十个晚上，也没找到路返回那座破村子。看看你能不能给咱们带来好运吧。都动起来！”
            }

            public class BP_AreaEnterPoint
            {
                public const string MEETING_EAST        = "41d1c7be5ef646b3b2c77e103ac593ee";   //Quetza-al_Khet_Tooltip_EnterTo_Meeting_East
                public const string VILLAGE_SOUTH       = "c8749c59db274bf5ab9222218213872d";   //Quetza-al_Khet_Tooltip_EnterTo_Village_South1

            }

            public class Item
            {

                public const string BAYONET_CHAIN_KNIFE = "2b127b592f7c4d76afa615543c3405a1";   //链锯刺刀, BayonetChainKnife_Item
                public const string TEMPESTUS_CARAPACE_ELITE_BACKPACK   = "3475135047dc4717b8860b8f611ccd39";   //暴风坚甲精英背包, TempestusCarapaceEliteBackPack_Item
                public const string ARCH_MILITAN_HOOD   = "6584ceb231f4495cb5eaaad667de246b";   //首席战士披风, ArchmilitantHood_Item
                public const string STUPOR              = "5cf6c50f53cb4b1b9f98961158654810";   //静滞枪弹, LonglasCH04_Item
            }

            public class Flag
            {
                public const string FIND_CORPSE         = "a6501d3a13294177b9a05204cd89d982";    //Quetaza_WinterscaleRedeem_CrewCorpse
            }
        }
    }
}
