using HarmonyLib;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.JsonSystem;
using Kingmaker.Designers.EventConditionActionSystem.Actions;
using Kingmaker.Designers.EventConditionActionSystem.Evaluators;
using Kingmaker.ElementsSystem;

namespace SkipPuzzle.Galaxy
{
    internal class Aviorus_DriftingVoidShip : PuzzleHelper
    {
        //Velve Puzzle
        protected override bool SkipPuzzle_impl(ref BlueprintsCache __instance)
        {
            ActionList setPressure = SetPressure(ref __instance);
            ActionList removeGas = RemoveGas(ref __instance);

            if (null == setPressure || null == removeGas)
                return false;

            //Solve puzzle on any of valves interacted
            ActionList solvePuzzle = new() { Actions = setPressure.Actions.AddRangeToArray(removeGas.Actions) };
            return BPHelper.SetActions(VALVES, solvePuzzle, ref __instance);
        }

        private static readonly string[] VALVES =
        {
            AssetID.ActionsHolder.PRESSURE_ADD_1,
            AssetID.ActionsHolder.PRESSURE_ADD_2,
            AssetID.ActionsHolder.PRESSURE_ADD_4,
            AssetID.ActionsHolder.PRESSURE_ADD_5,
            AssetID.ActionsHolder.PRESSURE_ADD_7,
        };

        private static ActionList SetPressure(ref BlueprintsCache __instance)
        {
            ActionList setPressure = null;
            do
            {
                var checker = BPHelper.GetChecker(AssetID.ActionsHolder.PRESSURE_ADD_1, 0, ref __instance);
                if (!BPHelper.HasEnoughActions(checker?.IfTrue))
                    break;

                var addPressure = checker.IfTrue.Actions[0] as IncrementFlagValue;
                if (null == addPressure)
                    break;

                addPressure.Value = new IntConstant() { Value = 10 };
                setPressure = checker.IfTrue;
            } while (false);

            return setPressure;
        }

        private static ActionList RemoveGas(ref BlueprintsCache __instance)
        {
            ActionList removeGas = null;
            do
            {
                var checkIsZero = BPHelper.GetChecker(AssetID.ActionsHolder.GAS_CONTROL, 0, ref __instance);
                if (!BPHelper.HasEnoughActions(checkIsZero?.IfFalse))
                    break;

                var checkIsTen = checkIsZero.IfFalse.Actions[0] as Conditional;
                if (!BPHelper.HasEnoughActions(checkIsTen?.IfTrue))
                    break;

                removeGas = checkIsTen.IfTrue;
            } while (false);

            return removeGas;
        }

        private class AssetID
        {
            public class ActionsHolder
            {
                public const string PRESSURE_ADD_1 = "82f2603fb6f1d0c409e81a4de97eac51";    //Valve1_Actions
                public const string PRESSURE_ADD_2 = "6a38d3c1b28c28f4db4f6493794817d6";    //Valve2_Actions
                public const string PRESSURE_ADD_4 = "1dd9ae62f080a9e44891cf369da17365";    //Valve4_Actions
                public const string PRESSURE_ADD_5 = "be904df805a6ec74e9e5b0150b84cff4";    //Valve5_Actions
                public const string PRESSURE_ADD_7 = "b1fb790f583545149b9d7ba9508be834";    //Valve7_Actions
                public const string GAS_CONTROL     = "705bc4d76da529f4bb4985c73fc2457b";   //Cogitator_GasControl_Actions
            }
        }
    }
}
