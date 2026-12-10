using HarmonyLib;
using Kingmaker.Blueprints;
using Kingmaker.Blueprints.Area;
using Kingmaker.Designers.EventConditionActionSystem.Actions;
using Kingmaker.ElementsSystem;

namespace SkipPuzzle.DLC4_ProcessionalOfTheDamned
{
    internal class VoidHound : PuzzleHelper
    {
        protected override bool SkipPuzzle_impl()
        {
            return SkipBookWorm()
                && SkipTrap()
                && SkipGasRoom();
        }

        private static bool SkipBookWorm()
        {

            var showBark = ShowBark();
            var showStash = ShowStash();
            if (null == showBark || null == showStash)
                return false;

            var solvePuzzle = new ActionList()
                { Actions = showBark.AddRangeToArray(showStash) };

            return BPHelper.SetActions(AssetID.ActionsHolder.SHELF_1, solvePuzzle)
                && BPHelper.SetActions(AssetID.ActionsHolder.SHELF_2, solvePuzzle)
                && BPHelper.SetActions(AssetID.ActionsHolder.SHELF_3, solvePuzzle)
                && BPHelper.SetActions(AssetID.ActionsHolder.SHELF_4, solvePuzzle);
        }

        private static GameAction[] ShowBark()
        {

            var checker_ShelfFull = BPHelper.GetChecker(AssetID.ActionsHolder.CLOSE_SHELF, 0);
            if (!BPHelper.HasEnoughActions(checker_ShelfFull?.IfTrue, 1))
                return null;

            var checker_CheckFlag = checker_ShelfFull.IfTrue.Actions[0] as Conditional;
            var showBark = checker_CheckFlag?.IfTrue;
            if (null == showBark)
                return null;

            return showBark.Actions;
        }

        private static GameAction[] ShowStash()
        {

            var checker_ShelfFull = BPHelper.GetChecker(AssetID.ActionsHolder.CHECK_SHELF, 0);
            if (!BPHelper.HasEnoughActions(checker_ShelfFull?.IfTrue, 1))
                return null;

            var checker_CheckFlag = checker_ShelfFull.IfTrue.Actions[0] as Conditional;
            var showStash = checker_CheckFlag?.IfTrue;
            if (null == showStash)
                return null;

            return showStash.Actions;
        }

        private static bool SkipTrap()
        {
            var zone = ResourcesLibrary.TryGetBlueprint<BlueprintScriptZone>(AssetID.ScriptZone.GENE_SCANNER);
            var fix_succ = ResourcesLibrary.TryGetBlueprint<ActionsHolder>(AssetID.ActionsHolder.FIX_SCANNER_SUCC);
            if (!BPHelper.HasEnoughActions(zone?.EnterActions, 1)
                || zone.EnterActions.Actions[0] is not Conditional checker_IsStella
                || !BPHelper.HasEnoughActions(fix_succ))
                return false;

            //Solve puzzle on scaner fixed
            BPHelper.SetCheckerAlwaysReturnTrue(checker_IsStella);
            BPHelper.AppendActions(fix_succ.Actions, zone.EnterActions.Actions);
            return BPHelper.SetActions(AssetID.ActionsHolder.FIX_SCANNER_FAIL, fix_succ.Actions);
        }

        private static bool SkipGasRoom()
        {
            var checker_valves = BPHelper.GetChecker(AssetID.ActionsHolder.CHECK_GAS_VALVES, 0);
            if (null == checker_valves)
                return false;
            BPHelper.SetCheckerAlwaysReturnTrue(checker_valves);

            //Solve puzzle on any valve interacted
            ActionList solvePuzzle = new() { Actions = [checker_valves] };
            return BPHelper.SetActions(ALL_GAS_VALVES, solvePuzzle);
        }

        private static readonly string[] ALL_GAS_VALVES =
        {
                AssetID.ActionsHolder.CH_Valve_01_Close_AH,
                AssetID.ActionsHolder.CH_Valve_02_Close_AH,
                AssetID.ActionsHolder.CH_Valve_03_Close_AH,
                AssetID.ActionsHolder.CH_Valve_04_Close_AH,
                AssetID.ActionsHolder.CH_Valve_05_Close_AH,
                AssetID.ActionsHolder.CH_Valve_06_Close_AH,
                AssetID.ActionsHolder.CH_Valve_01_Open_AH,
                AssetID.ActionsHolder.CH_Valve_02_Open_AH,
                AssetID.ActionsHolder.CH_Valve_04_Open_AH,
                AssetID.ActionsHolder.CH_Valve_05_Open_AH,
                AssetID.ActionsHolder.CH_Valve_06_Open_AH,
        };

        private class AssetID
        {
            public class ActionsHolder
            {
                public const string SHELF_1         = "4317ac6fd81945f9adaa15cc5d0b394c";   //CH_Bookshelf_01_AH
                public const string SHELF_2         = "cf17ba1ad5354163bb9a41bf4e61ba24";   //CH_Bookshelf_02_AH
                public const string SHELF_3         = "9210a0a249934c858e0e65329f0eadf6";   //CH_Bookshelf_03_AH
                public const string SHELF_4         = "5c5303ddc3f44048aeb7d22cabd65f1c";   //CH_Bookshelf_04_AH
                public const string CHECK_SHELF     = "87a06e2c86d44b81a80248b1144f5b2e";   //CH_BookSellCheck_AH
                public const string CLOSE_SHELF     = "e80530062a954af78d00dd1c9ca56738";   //CH_CloseBookSell_AH
                public const string FIX_SCANNER_SUCC = "ef0896e9e9104feaa30a9b8d4a41bd3b";  //CH_ScanerFix_01_Skill_PAH
                public const string FIX_SCANNER_FAIL = "cd0e78b7570a42908231a7b621748fd2";  //CH_ScanerFix_01_Skill_FAH
                public const string CHECK_GAS_VALVES = "e2d837e32ea547f2bdaf2b8b2946c115";  //CH_ValveState_AH
                public const string CH_Valve_01_Close_AH    = "213c65a4f9e64f29b0f11320cb756043";   //CH_Valve_01_Close_AH
                public const string CH_Valve_02_Close_AH    = "a7bf9da96ef541289834581461a8d3c0";   //CH_Valve_02_Close_AH
                public const string CH_Valve_03_Close_AH    = "b35d5bfefeaf4b57a666b0e2748e8a81";   //CH_Valve_03_Close_AH
                public const string CH_Valve_04_Close_AH    = "e2d740cbad5f44d9ab09f06db1a35dda";   //CH_Valve_04_Close_AH
                public const string CH_Valve_05_Close_AH    = "c3b16ecad4764f9e816f0690fd835ef1";   //CH_Valve_05_Close_AH
                public const string CH_Valve_06_Close_AH    = "6361aad5644d475ea1075b0361897a55";   //CH_Valve_06_Close_AH
                public const string CH_Valve_01_Open_AH     = "0b276a27dec04e61a4c485921a62d1b2";   //CH_Valve_01_Open_AH
                public const string CH_Valve_02_Open_AH     = "3893fce9bb524c52b70007eca4fff8f2";   //CH_Valve_02_Open_AH
                //public const string CH_Valve_03_Open_AH = "";//No Valve_03_Open
                public const string CH_Valve_04_Open_AH     = "e8e7fa17fa004444a353666399a00d3e";   //CH_Valve_04_Open_AH
                public const string CH_Valve_05_Open_AH     = "fa42bf189fec4a3581792b27ab1d885b";   //CH_Valve_05_Open_AH
                public const string CH_Valve_06_Open_AH     = "efc989e378ff468bba0161bb34a7b73f";   //CH_Valve_06_Open_AH
            }

            public class ScriptZone
            {
                public const string GENE_SCANNER    = "cbc31c481c8c419ea8a5a54d4a7c955f";   //CH_Scaner01_SZ
            }
        }
    }
}
