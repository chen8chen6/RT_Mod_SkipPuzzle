using HarmonyLib;
using Kingmaker.AreaLogic.Cutscenes;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.Designers.EventConditionActionSystem.Actions;
using Kingmaker.ElementsSystem;

namespace SkipPuzzle.MainCampaign
{
    internal class EuracV : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl(ref BlueprintsCache __instance)
        {
            bool isSucc = false;

            do
            {
                //Overrided ActionList
                ActionList solvePuzzle = ActionSolvePuzzle(
                    ActShowMutantLoot(ref __instance),
                    ActShowWiredLoot(ref __instance),
                    ActHideAllDevices(ref __instance),
                    ref __instance);
                if (null == solvePuzzle)
                    break;

                //Solve puzzle on any of Reagant Containers or Mixer interacted
                if (!BPHelper.SetActions(AssetID.ActionsHolder.ADD_REAGANT, solvePuzzle, ref __instance)
                    || !BPHelper.SetActions(AssetID.ActionsHolder.REMOVE_REAGANT, solvePuzzle, ref __instance)
                    || !BPHelper.SetActions(AssetID.ActionsHolder.ACTIVE_MIXER, solvePuzzle, ref __instance))
                    break;

                //Do not show devices on reward taken
                if (!BPHelper.SetActions(AssetID.ActionsHolder.TAKE_REWARD, new ActionList() { }, ref __instance))
                    break;

                isSucc = true;
            } while (false);

            return isSucc;
        }

        private GameAction ActShowMutantLoot(ref BlueprintsCache __instance)
        {
            Conditional checkerMutantLoot = BPHelper.GetChecker(AssetID.ActionsHolder.ACTIVE_MIXER, 0, ref __instance);
            ActionList showMutantLoot = checkerMutantLoot?.IfTrue;
            if (null == showMutantLoot || !showMutantLoot.HasActions)
                return null;

            return showMutantLoot.Actions[0];
        }

        private ActionList ActShowWiredLoot(ref BlueprintsCache __instance)
        {
            Conditional checkerMutantLoot = BPHelper.GetChecker(AssetID.ActionsHolder.ACTIVE_MIXER, 0, ref __instance);
            ActionList? failActions = checkerMutantLoot?.IfFalse;
            if (null == failActions || !failActions.HasActions)
                return null;

            Conditional checkerWiredLoot = failActions.Actions[0] as Conditional;
            return checkerWiredLoot?.IfTrue;
        }

        private bool AddActionsOnFinished(ActionList acts, string sceneID, ref BlueprintsCache __instance)
        {
            bool isSucc = true;
            do
            {
                if (null == acts || !acts.HasActions)
                    break;

                var scene = __instance.Load(sceneID) as Cutscene;
                ActionList onFinished = scene?.OnFinished;
                if (null == onFinished)
                    break;

                onFinished.Actions = onFinished.Actions.AddToArray(acts.Actions[0]);
                isSucc = true;
            } while (false);

            return isSucc;
        }

        private ActionList ActHideAllDevices(ref BlueprintsCache __instance)
        {
            Conditional checkMixProcess = BPHelper.GetChecker(AssetID.ActionsHolder.ADD_REAGANT, 1, ref __instance);
            var hideAllDevices = checkMixProcess?.IfTrue;
            if (null == hideAllDevices)
                return null;

            //Set all objects to be hided
            foreach (var act in hideAllDevices.Actions)
            {
                if (act is HideMapObject)
                {
                    var hideObj = act as HideMapObject;
                    hideObj.Unhide = false;
                }
            }
            return hideAllDevices;
        }

        private ActionList ActionSolvePuzzle(
            GameAction showMutantLoot,
            ActionList showWiredLoot,
            ActionList hideAllDevices,
            ref BlueprintsCache __instance)
        {
            //check null
            if (null == showMutantLoot
                || null == showWiredLoot
                || null == hideAllDevices)
                return null;

            //ShowWiredLoot on ShowMutantLoot finished
            if (!AddActionsOnFinished(showWiredLoot, AssetID.Scene.SHOW_MUTANT_LOOT, ref __instance))
                return null;

            //Hide all Devices after ShowWiredLoot End;
            ActionList res = new ActionList() { Actions = [showMutantLoot] };
            res.Actions = res.Actions.AddRangeToArray(hideAllDevices.Actions);
            return res;
        }

        private static class AssetID
        {
            public class ActionsHolder
            {
                public const string ADD_REAGANT     = "bf38542ad63a4432a4eb959ec86ba55a";   //Reagent2Container_Action
                public const string REMOVE_REAGANT  = "44660b27c0be4e3180792795de14a840";   //Reagent2Container_ActionRemove
                public const string ACTIVE_MIXER    = "2525cfc3d08247d0a4534ee4336f0dba";   //Reagent2MixRight_CheckPassedActions
                public const string TAKE_REWARD     = "a79177a3c3a14675a4bf9ac465696393";   //MachineTakeItem_Action
            }

            public class Scene
            {
                public const string SHOW_MUTANT_LOOT = "244c55d873d34db094618a7d715b9e94";  //MutantBloodLoot
            }
        }
    }
}
