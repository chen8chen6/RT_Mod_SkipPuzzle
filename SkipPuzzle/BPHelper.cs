using Kingmaker.AreaLogic.Etudes;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.Designers.EventConditionActionSystem.Actions;
using Kingmaker.ElementsSystem;
using System.Data;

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
            return (Conditional)GetAction(guid, idx, ref __instance);
        }

        public static GameAction GetAction(string guid, int idx, ref BlueprintsCache __instance)
        {
            var ah = (ActionsHolder)__instance.Load(guid);
            return HasEnoughActions(ah, idx + 1)
                ? ah.Actions.Actions[idx]
                : null;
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

        public static LockFlag Action_LockFlag(string flagId)
        {
            var flag = ResourcesLibrary.TryGetBlueprint<BlueprintUnlockableFlag>(flagId);
            if (null == flag) return null;

            return new LockFlag() { m_Flag = flag.ToReference<BlueprintUnlockableFlagReference>() };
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

        public static void SetCheckerAlwaysReturnTrue(BlueprintEtude checker)
        {
            if (null != checker)
                SetCheckerAlwaysReturnTrue(checker.ActivationCondition);
        }

        public static bool HasEnoughActions(ActionList al, int num = 1)
        {
            return null != al
                && al.HasActions
                && al.Actions.Length >= num;
        }
        public static bool HasEnoughActions(ActionsHolder ah, int num = 1) { return (null != ah) && HasEnoughActions(ah.Actions, num); }
    }
}
