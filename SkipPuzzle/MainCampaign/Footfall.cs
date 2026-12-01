using HarmonyLib;
using Kingmaker;
using Kingmaker.AreaLogic.Etudes;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Quests;
using Kingmaker.Designers.EventConditionActionSystem.Conditions;
using Kingmaker.DialogSystem.Blueprints;
using Kingmaker.ElementsSystem;

namespace SkipPuzzle.MainCampaign
{
    internal class Footfall : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl()
        {
            return SkipContainerPassword()
                && SkipBuilderPuzzle();
        }

        private static readonly string[] ALL_BUTTONS =
        {
            AssetID.ActionsHolder.BUTTON_A,
            AssetID.ActionsHolder.BUTTON_B,
            AssetID.ActionsHolder.BUTTON_C,
            AssetID.ActionsHolder.BUTTON_D,
        };

        //港口的集装箱
        private static bool SkipContainerPassword()
        {
            ActionList solvePuzzle = new ActionList()
            {
                Actions = new GameAction[]
                {
                    BPHelper.Action_UnlockFlag(AssetID.Flag.A_PRESSED, 0),
                    BPHelper.Action_UnlockFlag(AssetID.Flag.B_PRESSED, 0),
                    BPHelper.Action_UnlockFlag(AssetID.Flag.C_PRESSED, 0),
                    BPHelper.Action_UnlockFlag(AssetID.Flag.D_PRESSED, 0),
                    BPHelper.Action_LockFlag(AssetID.Flag.WRONG_SEQUENCE),
                }
            };

            //check if ActionList abailable
            foreach (var act in solvePuzzle.Actions)
            {
                if (null == act) return false;
            }

            //Solve puzzle on any button pressed
            return BPHelper.SetActions(ALL_BUTTONS, solvePuzzle);
        }

        //创始人的礼物
        private static bool SkipBuilderPuzzle()
        {
            /*
             * 原流程为:
             * 1. 与历史学家对话, start etude RumorChapel and RumorBridge
             * 2. 去小教堂拿字条, RumorChapel自动触发: 1)completed RumorChapel; 2)start ArcheologyDocks
             * 3. 去港口吧台拿字条, 触发ActionsHolder_ArcheologyDocks, 该AH 1)Complete Etude ArcheologyDocks; 2)Start etude (ArcheologySlumsTonnel)
             * 4. 去大桥下拿字条, ArcheologySlumsTonnel自动触发, completed, 同时Start ArcheologyStatue和 FootfallArcheology_ArchStatue00(在FootfallArcheology_quest的ObjectiveTrigger里)
             * 5. 访问雕像旁的沉思者, 某个答案会start FootfallArcheology_ArchStatue01, 该Etude start时会Show Object from scene ArcheologyFinal
             * 6. 去拿奖励, ArcheologyFinal_Action会将任务设为完成
             * 7. 回去找历史学家对话, 通过检测任务(FootfallArcheology_quest)状态解锁对话
             */

            return SolvePuzzleOnTalkEnd()
                && SetFounderLogAccessable()
                && PreventDoubleRewarded();
        }

        private static readonly string[] QUEST_OBJECTIVES =
        {
            AssetID.BP_Objective.BRIDGE_RUMOR,
            AssetID.BP_Objective.ARCH_01_WINDOW,
            AssetID.BP_Objective.ARCH_02_TUNNEL,
            AssetID.BP_Objective.ARCH_03_STATUE,
        };

        private static bool SolvePuzzleOnTalkEnd()
        {
            //Complete relative objectives on dialog ends
            ActionList completeObjectives = CompleteObjectives();
            ActionList getRewards = GetRewards();
            var hintBridge = ResourcesLibrary.TryGetBlueprint<BlueprintCue>(AssetID.BP_Cue.HINT_BRIDGE);
            var hintChapel = ResourcesLibrary.TryGetBlueprint<BlueprintCue>(AssetID.BP_Cue.HINT_CHAPEL);
            if (null == completeObjectives
                || null == getRewards
                || null == hintBridge?.OnStop
                || null == hintChapel?.OnStop)
                return false;

            ActionList solvePuzzle = new ActionList { Actions = completeObjectives.Actions.AddRangeToArray(getRewards.Actions) };
            BPHelper.Clear(ref hintBridge.OnStop);
            hintChapel.OnStop = solvePuzzle;
            return true;
        }

        private static ActionList CompleteObjectives()
        {
            //Complete Objectives
            ActionList completeObjectives = new() { Actions = new GameAction[QUEST_OBJECTIVES.Length * 2] };
            for (int i = 0; i < QUEST_OBJECTIVES.Length; ++i)
            {
                string objectiveId = QUEST_OBJECTIVES[i];
                completeObjectives.Actions[i * 2] = BPHelper.Action_GiveObjective(objectiveId);
                completeObjectives.Actions[i * 2 + 1] = BPHelper.Action_CompleteObjective(objectiveId);

                if (null == completeObjectives.Actions[i * 2]
                    || null == completeObjectives.Actions[i * 2 + 1])
                    return null;
            }

            return completeObjectives;
        }

        private static ActionList GetRewards()
        {
            //Add rewards
            var addItem1 = BPHelper.Action_AddItemToPlayer(AssetID.Item.RIGHTEOUS_FURY_CAPE);
            var addItem2 = BPHelper.Action_AddItemToPlayer(AssetID.Item.FOCUS_INCENSE);
            if (null == addItem1 || null == addItem2)
                return null;

            return new ActionList { Actions = [addItem1, addItem2] };
        }

        private static bool SetFounderLogAccessable()
        {
            //Show founder log on quest started/completed
            var cogAns = ResourcesLibrary.TryGetBlueprint<BlueprintAnswer>(AssetID.BP_Ans.FOUNDER_COGITATOR);
            var archStatue = ResourcesLibrary.TryGetBlueprint<BlueprintQuestObjective>(AssetID.BP_Objective.ARCH_03_STATUE)
                ?.ToReference<BlueprintQuestObjectiveReference>();
            if (null == cogAns || null == archStatue)
                return false;

            var isStarted = new ObjectiveStatus() { m_QuestObjective = archStatue, State = QuestObjectiveState.Started };
            var isCompleted = new ObjectiveStatus() { m_QuestObjective = archStatue, State = QuestObjectiveState.Completed };
            var checker = new ConditionsChecker() { Conditions = [isStarted, isCompleted], Operation = Operation.Or };
            cogAns.ShowConditions = checker;
            return true;
        }

        private static bool PreventDoubleRewarded()
        {
            //Hide original reward to prevent being double rewarded
            var revealReward = ResourcesLibrary.TryGetBlueprint<BlueprintEtude>(AssetID.Etude.REVEAL_REWARD);
            if (null == revealReward)
                return false;

            revealReward.Components = [];
            return true;
        }

        private class AssetID
        {
            public class ActionsHolder
            {
                public const string BUTTON_A = "cb12ae2838fb4a26bef25c3e74d1c2a8";      //Button_A_CheckPassedActions
                public const string BUTTON_B = "4fb0d3dc2fa846309d49e0be297a606a";      //Button_B_CheckPassedActions
                public const string BUTTON_C = "aaebbc1cb93442bfa0112cd65f1d3aac";      //Button_C_CheckPassedActions
                public const string BUTTON_D = "d4baab213be04030a8ef435e3b8d69b6";      //Button_D_CheckPassedActions
            }

            public class Flag
            {
                public const string A_PRESSED = "de77ecb43b2b40fc931ed5c774ab7785";     //Footfall_Dock_Door_A
                public const string B_PRESSED = "b9461f43cdf14c4abe7c72111e73c9ae";     //Footfall_Dock_Door_B
                public const string C_PRESSED = "3e92c5a233f64093b6acce43777e80ef";     //Footfall_Dock_Door_C
                public const string D_PRESSED = "5e013b359bd6486bad8ee5bddad9c687";     //Footfall_Dock_Door_D
                public const string WRONG_SEQUENCE = "0c31c3fd79664d178e6d217d4176f3fb";//Footfall_Dock_Door_False
            }

            public class Etude
            {
                public const string REVEAL_REWARD = "451aa26a397d48baad161d4e5b31e934"; //FootfallArcheology_ArchStatue01
            }

            public class BP_Cue
            {
                public const string HINT_BRIDGE = "36bec1fc85374a6290a5241fbe1df722";   //"The first location from the riddles isn't far from here..."
                public const string HINT_CHAPEL = "866632e790af44a9b9ce067c4004ef6b";   //"The second location is the lantern of the Great Cathedral..."

            }

            public class BP_Ans
            {
                public const string FOUNDER_COGITATOR = "112c7c79afc04847a745a137c23480b8"; //[Use the keys to enter two words: "Realising design"]
            }

            public class BP_Objective
            {
                public const string BRIDGE_RUMOR    = "a8ce1060a4c0480fb2bb0841257ace47";   //Objective_0001 [ArcheologyBridge_rumour]
                public const string ARCH_01_WINDOW  = "a5d7debc944043709dfc6e730a9f0bf9";   //01_ArchWindow [FootfallArcheology_quest]
                public const string ARCH_02_TUNNEL  = "a2f1c743694c420e8db288f7fb122dc5";   //02_ArchTunnel [FootfallArcheology_quest]
                public const string ARCH_03_STATUE  = "d69ae46c6738402ebbb7f119ca368d72";   //03_ArchStatue [FootfallArcheology_quest]
            }

            public class Item
            {
                public const string RIGHTEOUS_FURY_CAPE = "f77bfa73e8fe467e8b60eeac96adfa07";   //RighteousFuryCape_Item
                public const string FOCUS_INCENSE       = "dbc2d63f9ce94b939835924db4b00c0b";   //FocusIncense_Item

            }
        }
    }
}
