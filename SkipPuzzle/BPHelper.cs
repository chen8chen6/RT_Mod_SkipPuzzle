using Kingmaker.AreaLogic.Etudes;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Area;
using Kingmaker.Blueprints.Items;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.Blueprints.Quests;
using Kingmaker.Designers.EventConditionActionSystem.Actions;
using Kingmaker.Designers.EventConditionActionSystem.Conditions;
using Kingmaker.Designers.Quests.Common;
using Kingmaker.DialogSystem.Blueprints;
using Kingmaker.ElementsSystem;

namespace SkipPuzzle
{
    internal class BPHelper
    {
        public static bool SetActions(string guid, ActionList actions, ref BlueprintsCache __instance)
        {
            ActionsHolder ah = (ActionsHolder)__instance.Load(guid);
            if (null == ah)
                return false;

            ah.Actions = actions;
            return true;
        }

        public static bool SetActions(string[] guidList, ActionList actions, ref BlueprintsCache __instance)
        {
            int cnt = 0;
            foreach (var guid in guidList)
            {
                if (SetActions(guid, actions, ref __instance))
                    ++cnt;
                else
                    break;
            }
            return cnt == guidList.Length;
        }

        public static Conditional GetChecker(string guid, int idx, ref BlueprintsCache __instance)
        {
            return GetAction(guid, idx, ref __instance) as Conditional;
        }

        public static GameAction GetAction(string guid, int idx, ref BlueprintsCache __instance)
        {
            var ah = (ActionsHolder)__instance.Load(guid);
            if (!HasEnoughActions(ah, idx + 1))
                return null;

            return ah.Actions.Actions[idx];
        }

        public static UnlockFlag Action_UnlockFlag(string flagId, int val)
        {
            var flag = ResourcesLibrary.TryGetBlueprint<BlueprintUnlockableFlag>(flagId);
            if (null == flag) return null;

            return new UnlockFlag()
            {
                m_flag = flag.ToReference<BlueprintUnlockableFlagReference>(),
                flagValue = val,
            };
        }

        public static GiveObjective Action_GiveObjective(string objectiveId)
        {
            var objective = ResourcesLibrary.TryGetBlueprint<BlueprintQuestObjective>(objectiveId);
            var objRef = objective?.ToReference<BlueprintQuestObjectiveReference>();

            if (null == objRef) return null;

            return new GiveObjective() { m_Objective = objRef };
        }

        public static SetObjectiveStatus Action_CompleteObjective(string objectiveId)
        {
            var objective = ResourcesLibrary.TryGetBlueprint<BlueprintQuestObjective>(objectiveId);
            var objRef = objective?.ToReference<BlueprintQuestObjectiveReference>();

            if (null == objRef) return null;

            return new()
            {
                m_Objective = objRef,
                Status = SummonPoolCountTrigger.ObjectiveStatus.Complete
            };
        }

        public static LockFlag Action_LockFlag(string flagId)
        {
            var flag = ResourcesLibrary.TryGetBlueprint<BlueprintUnlockableFlag>(flagId);
            if (null == flag) return null;

            return new LockFlag() { m_Flag = flag.ToReference<BlueprintUnlockableFlagReference>() };
        }

        public static TeleportParty Action_TeleportParty(string areaID)
        {
            var entry = ResourcesLibrary.TryGetBlueprint<BlueprintAreaEnterPoint>(areaID);
            if (null == entry) return null;

            return new TeleportParty() { m_exitPositon = entry.ToReference<BlueprintAreaEnterPointReference>() };
        }

        public static AddItemToPlayer Action_AddItemToPlayer(string itemID, int quantity = 1)
        {

            var item = ResourcesLibrary.TryGetBlueprint<BlueprintItem>(itemID);
            if (null == item) return null;

            return new AddItemToPlayer() { m_ItemToGive = item.ToReference<BlueprintItemReference>(), Quantity = quantity };
        }

        public static void SetCheckerAlwaysReturnTrue(ConditionsChecker checker)
        {
            if (null != checker)
                checker.Conditions = null;
        }

        public static void SetCheckerAlwaysReturnTrue(Conditional checker)
        {
            if (null != checker)
                SetCheckerAlwaysReturnTrue(checker.ConditionsChecker);
        }

        public static void SetCheckerAlwaysReturnFalse(ConditionsChecker checker)
        {
            if (null != checker)
                checker.Conditions = [new False()];
        }

        public static bool HideAnswers(string ansListId, int[] indice)
        {
            var ansList = ResourcesLibrary.TryGetBlueprint<BlueprintAnswersList>(ansListId);
            if (null == ansList || null == ansList.Answers || 0 == ansList.Answers.Count)
                return false;

            foreach (var idx in indice)
            {
                if (idx >= ansList.Answers.Count) return false;

                var ans = ansList.Answers[idx]?.Get() as BlueprintAnswer;
                if (null == ans) return false;

                BPHelper.SetCheckerAlwaysReturnFalse(ans.ShowConditions);
            }
            return true;
        }


        public static bool HasEnoughActions(ActionList al, int num = 1)
        {
            return null != al
                && al.HasActions
                && al.Actions.Length >= num;
        }
        public static bool HasEnoughActions(ActionsHolder ah, int num = 1) { return (null != ah) && HasEnoughActions(ah.Actions, num); }

        public static void Clear(ref ActionList al) { al.Actions = []; }
    }
}
