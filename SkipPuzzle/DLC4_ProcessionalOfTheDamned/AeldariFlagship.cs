using HarmonyLib;
using Kingmaker.AreaLogic.Cutscenes;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Area;
using Kingmaker.Designers.EventConditionActionSystem.Actions;
using Kingmaker.Designers.EventConditionActionSystem.Conditions;
using Kingmaker.DialogSystem.Blueprints;
using Kingmaker.ElementsSystem;


namespace SkipPuzzle.DLC4_ProcessionalOfTheDamned
{
    internal class AeldariFlagShip : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl()
        {
            return SkipZergSwarm()
                && SkipPhantomFight()
                && SkipBoneSinger();
        }

        private static bool SkipZergSwarm()
        {
            //set bomb(need one)
            var ans = ResourcesLibrary.TryGetBlueprint<BlueprintAnswer>(AssetID.BP_Answer.P1_ANS);
            var setBomb = ResourcesLibrary.TryGetBlueprint<ActionsHolder>(AssetID.ActionsHolder.P1_SET_BOMB);
            var burnStair = ResourcesLibrary.TryGetBlueprint<ActionsHolder>(AssetID.ActionsHolder.P1_BURN_STAIR);
            var zone = ResourcesLibrary.TryGetBlueprint<BlueprintScriptZone>(AssetID.ScriptZone.P1_TRIG);
            if (null == ans || null == setBomb?.Actions || null == burnStair?.Actions || null == zone?.EnterActions)
                return false;

            //Set bomb without a bomb
            var checker_hasBomb = BPHelper.GetChecker(AssetID.ActionsHolder.P1_SET_BOMB, 0);
            if (null == checker_hasBomb)
                return false;
            BPHelper.SetCheckerAlwaysReturnTrue(checker_hasBomb);

            //Solve puzzle on dialog finished
            GameAction[] solvePuzzle = setBomb.Actions.Actions;
            solvePuzzle = solvePuzzle.AddRangeToArray(burnStair.Actions.Actions);
            solvePuzzle = solvePuzzle.AddRangeToArray(zone.EnterActions.Actions);

            ans.OnSelect = new ActionList() { Actions = solvePuzzle };
            return true;
        }

        private static bool SkipPhantomFight()
        {
            var ans = ResourcesLibrary.TryGetBlueprint<BlueprintAnswer>(AssetID.BP_Answer.P2_ANS);
            var zone = ResourcesLibrary.TryGetBlueprint<BlueprintScriptZone>(AssetID.ScriptZone.P2_TRIG);
            var sldInq = ResourcesLibrary.TryGetBlueprint<ActionsHolder>(AssetID.ActionsHolder.P2_SHIELD_INQ);
            if (null == ans || null == sldInq?.Actions || null == zone?.EnterActions)
                return false;

            //Solve puzzle on dialog finished
            ans.OnSelect = sldInq.Actions;
            return BPHelper.AppendOnFinished(AssetID.Cutscene.P2_INQ_SHIELDED, zone.EnterActions);
        }

        private static bool SkipBoneSinger()
        {
            var ans = ResourcesLibrary.TryGetBlueprint<BlueprintAnswer>(AssetID.BP_Answer.P3_ANS);
            var btnBridge = ResourcesLibrary.TryGetBlueprint<ActionsHolder>(AssetID.ActionsHolder.P3_BRIDGE);
            var btnPlat = ResourcesLibrary.TryGetBlueprint<ActionsHolder>(AssetID.ActionsHolder.P3_PLAT);
            var zone = ResourcesLibrary.TryGetBlueprint<BlueprintScriptZone>(AssetID.ScriptZone.P3_TRIG);
            if (null == ans || null == btnBridge?.Actions || null == btnPlat?.Actions || null == zone?.EnterActions)
                return false;

            //Solve puzzle on dialog finished
            ans.OnSelect = btnBridge.Actions;
            return BPHelper.AppendOnFinished(AssetID.Cutscene.P3_BRIDGE_REMOVED, btnPlat.Actions)
                && BPHelper.AppendOnFinished(AssetID.Cutscene.P3_PLAT_DROP_NO_BRIDGE, zone.EnterActions);
        }

        private class AssetID
        {
            public class ActionsHolder
            {
                public const string P1_SET_BOMB = "41e3bab0f0904f448d6b8513c3f071e1";//P1_Set_Up_Explosives_Actions
                public const string P1_BURN_STAIR = "04e2b54a5251496aa910c7b4a2ae250b";//P1_Blow_Up_Crystals_Actions
                public const string P2_SHIELD_INQ = "8b2e58f4d66f465db26323f7ee6af147";//P2_Shield_Inq_Actions
                public const string P3_BRIDGE = "bc8f50f761554a05a9be4dd969af5444";//P3_Bridge_Button_Actions
                public const string P3_PLAT = "e53d5989058847dc8a03af763c6e1ce4";//P3_Platform_Button_Actions
            }

            public class ScriptZone
            {
                public const string P1_TRIG = "84559c7e5ada40d2ae8f9de855556fd1";//GW_Puzzle1_Invasion
                public const string P2_TRIG = "7b3983ef7fc24698818aaf88e2cbf170";//GW_P2_ScriptZone
                public const string P3_TRIG = "11366444e90f4ccaa059a4bd74185365";//GW_P3_ScriptZone
            }

            public class BP_Answer
            {
                public const string P1_ANS = "1834647a00894772b423a05084cd1b8c";
                public const string P2_ANS = "a87f4d0197ff420fa5dd58fe61d3cd63";
                public const string P3_ANS = "40faec7816824b0ea2f1ae6e02e706f2";
            }

            public class Cutscene
            {
                public const string P2_INQ_SHIELDED = "f7d1a254987149c8b1f8273144160be5";//GW_Enable_Inq_Shield_CS
                public const string P3_BRIDGE_REMOVED = "2663b4fae82c4e67ab17076dde588738";//GW_P3_Button_Open_Bridge_CS
                public const string P3_PLAT_DROP_NO_BRIDGE = "a88c729d778c4fdaac549f2bfdec0315";//GW_P3_CS_Bridge_Open
            }
        }
    }
}
