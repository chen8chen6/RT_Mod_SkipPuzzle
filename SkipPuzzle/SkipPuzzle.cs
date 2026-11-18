using HarmonyLib;
using Kingmaker.Blueprints.JsonSystem;
using SkipPuzzle.DLC1_Void_Shadows;

namespace SkipPuzzle
{
    [HarmonyPatch(typeof(BlueprintsCache))]
    static class BlueprintsCache_Patches
    {
        public static bool loaded = false;

        [HarmonyPatch(nameof(BlueprintsCache.Init)), HarmonyPostfix]
        public static void Postfix(ref BlueprintsCache __instance)
        {
            if (loaded) return;
            loaded = true;

            var helpers = new PuzzleHelper[] { new VoidShipShrine() };

            foreach (PuzzleHelper helper in helpers)
                helper.SkipPuzzle(ref __instance);

        }
    }

    internal abstract class PuzzleHelper
    {
        public abstract void SkipPuzzle(ref BlueprintsCache __instance);
    }
}
