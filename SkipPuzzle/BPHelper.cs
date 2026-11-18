using Kingmaker.AreaLogic.Etudes;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.Cheats;
using Kingmaker.Designers.EventConditionActionSystem.Actions;
using Kingmaker.Designers.EventConditionActionSystem.Conditions;
using Kingmaker.ElementsSystem;
using UnityEngine;
using static UnityEngine.VFX.VFXTypeAttribute;

namespace SkipPuzzle
{
    internal class BPHelper
    {
        public static void SetActions(string guid, ActionList actions, ref BlueprintsCache __instance)
        {
            ActionsHolder ah = (ActionsHolder)__instance.Load(guid);
            if (null == ah) return;

            ah.Actions = actions;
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
