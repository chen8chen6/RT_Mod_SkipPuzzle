using HarmonyLib;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.DialogSystem.Blueprints;
using Kingmaker.ElementsSystem;

namespace SkipPuzzle.DLC1_VoidShadows
{
    internal class AstropathicChapel : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl(ref BlueprintsCache __instance)
        {
            const string TO_FIND_ADELINE    = "57b8c891a94042bd869108c77dea563c";   //BlueprintCue: RT choose to find Adeline
            const string LAST_SPECTRE       = "592c403bbaab4095a56522bb5894f000";   //ActionsHolder: Sevitsia_True_Choice_CheckPassedActions
            var helpWeiss = ResourcesLibrary.TryGetBlueprint<BlueprintCue>(TO_FIND_ADELINE);
            var lastSpectre = ResourcesLibrary.TryGetBlueprint<ActionsHolder>(LAST_SPECTRE);

            //Adeline appears on finishing talk with Weiss
            if (null != helpWeiss && null != lastSpectre && null != lastSpectre.Actions)
            {
                helpWeiss.OnStop = lastSpectre.Actions;
                return true;
            }

            return false;
        }
    }
}
