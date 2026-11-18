using Kingmaker.AreaLogic.Etudes;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.Designers.EventConditionActionSystem.Actions;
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

        public static Conditional GetChecker(string guid, int idx, ref BlueprintsCache __instance)
        {
            return (Conditional)GetAction(guid, idx, ref __instance);
        }

        public static GameAction GetAction(string guid, int idx, ref BlueprintsCache __instance)
        {
            var ah = (ActionsHolder)__instance.Load(guid);
            return ah.Actions.Actions[idx];
        }

        public static void SetCheckerAlwaysReturnTrue(Conditional checker)
        {
            checker.ConditionsChecker.Conditions = null;
        }

        public static void SetCheckerAlwaysReturnTrue(BlueprintEtude checker)
        {
            checker.ActivationCondition.Conditions = null;
        }
    }
}
