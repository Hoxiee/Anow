using Game.Scripts._Debug;
using Game.Scripts.Core.MenuManagement;
using Game.Scripts.Core.ModSystem;
using Game.Scripts.Core.ModSystem.Utility;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace CC.Console
{
    public static class ConsoleCommandsModSystem
    {
        [RegisterCommand("Mod.Load", Help = "Load mod from mod file (.amod)")]
        private static void LoadMod(string[] args)
        {
            string mod;
            switch (args.Length)
            {
                case 0:
                    Console.LogError("Too few arguments (args: file.amod)");
                    return;
                case 1:
                    mod = args[0];
                    break;
                default:
                    Console.LogError("Too many arguments (args: file.amod)");
                    return;
            }

            if (ModLoader.Load(mod))
            {
                Console.Log($"[MOD SYSTEM] Mod \"{mod}\" successful loaded");
            }
            else
            {
                Console.LogError($"[MOD SYSTEM] Mod \"{mod}\" loaded with error");
            }
        }

        [RegisterCommand("Mod.Unload", Help = "Unload mod from ModStorage")]
        private static void UnloadMod(string[] args)
        {
            string mod;
            switch (args.Length)
            {
                case 0:
                    Console.LogError("Too few arguments (args: modID)");
                    return;
                case 1:
                    mod = args[0];
                    break;
                default:
                    Console.LogError("Too many arguments (args: modID)");
                    return;
            }

            ModLoader.Unload(mod);
            Console.Log($"[MOD SYSTEM] Mod \"{mod}\" successful unloaded");
        }

        [RegisterCommand("Mod.Pack", Help = "Pack mod from directory with source")]
        private static void PackMod(string[] args)
        {
            string mod;
            switch (args.Length)
            {
                case 0:
                    Console.LogError("Too few arguments (args: directory)");
                    return;
                case 1:
                    mod = args[0];
                    break;
                default:
                    Console.LogError("Too many arguments (args: directory)");
                    return;
            }

            if (ModPacker.Pack(mod))
            {
                Console.Log($"[MOD SYSTEM] Mod <color=orange>\"{mod}\"</color> successfully packed");
            }
            else
            {
                Console.LogError($"[MOD SYSTEM] Mod <color=orange>\"{mod}\"</color> is not packed due at error");
            }
        }

        [RegisterCommand("Mod.Unpack", Help = "Unpack mod from file to sources directory")]
        private static void UnpackMod(string[] args)
        {
            string mod;

            switch (args.Length)
            {
                case 0:
                    Console.LogError("Must specify the file name");
                    return;
                case 1:
                    mod = args[0];
                    break;
                default:
                    Console.LogError("Too many arguments (args: file)");
                    return;
            }

            var result = ModPacker.Unpack(mod);
            if (result)
            {
                Console.Log($"[MOD SYSTEM] Mod <color=orange>\"{mod}\"</color> successfully unpacked");
            }
            else
            {
                Console.LogError($"[MOD SYSTEM] Mod <color=orange>\"{mod}\"</color> is not unpacked due at error");
            }
        }
    }
    
    public static class ConsoleCommandsMenuManager
    {
        #region WIN COMMANDS
        
        [RegisterCommand("Win", Help = "Open Windows Manager")]
        private static void ShowWindowsManager(string[] args)
        {
            DebugWindowManager.ToggleWindowsManager();
        }
        
        [RegisterCommand("Win.Menus", Help = "Open MenuManager window")]
        private static void ShowMenuManager(string[] args)
        {
            if (DebugWindowManager.ShowWindow("MenuManager") == false)
            {
                Console.LogError($"[DEBUG] Error when opening the Menu and Scene Manager");
            }
        }

        [RegisterCommand("Win.Scenes", Help = "Open SceneManager window")]
        private static void ShowSceneManager(string[] args)
        {
            ShowMenuManager(args);
        }

        [RegisterCommand("Win.Localization", Help = "Open LocalizationManager window")]
        private static void ShowLocalizationManager(string[] args)
        {
            if (DebugWindowManager.ShowWindow("LocalizationManager") == false)
            {
                Console.LogError($"[DEBUG] Error when opening the Localization Manager");
            }
        }

        #endregion

        #region MENU COMMANDS
        
        [RegisterCommand("Menu.Show", Help = "Open menu with MenuManager")]
        private static void Menu_Show(string[] args)
        {
            if (args.Length != 1)
            {
                Console.LogError($"[DEBUG] Menu.Show must have only 1 argument");
                return;
            }

            if (MenuManager.Show(args[0]) == false)
            {
                Console.LogError($"[DEBUG] MenuManager not contain menu \"{args[0]}\"");
            }
        }

        [RegisterCommand("Menu.Close", Help = "Close current menu")]
        private static void Menu_Close(string[] args)
        {
            if (MenuManager.CurrentMenu != null)
            {
                MenuManager.CurrentMenu.Hide();
            }
        }

        [RegisterCommand("Menu.Last", Help = "Show last opened menu")]
        private static void Menu_Last(string[] args)
        {
            MenuManager.ShowLast();
        }
        
        #endregion
    }
    
    public static class ConsoleCommandsTest
    {
        [RegisterCommand("Test.Dialog", Help = "Test dialog instance")]
        private static void TestDialog(string[] args)
        {
            var dialog = new Dialog.DialogData("Test Dialog", "Dialog for debugging the dialog system")
                .AddButton("CANCEL", new Color(0.99607f, 0.77647f, 0.73725f, 1), () =>
                {
                    Console.Log("<color=red>Cancel</color>");
                    MenuManager.CloseDialog();
                })
                .AddButton("SUBMIT", new Color(0.85882f, 0.99607f, 0.73725f, 1), () =>
                {
                    Console.Log("<color=lime>Submit</color>");
                    MenuManager.ShowDialog(
                        new Dialog.DialogData("Test Dialog Info", "This dialog can be closed")
                            .AddButton("CLOSE", new Color(0.93725f, 0.75686f, 0.75686f, 1), () =>
                            {
                                Console.Log("<color=red>Close</color>");
                                MenuManager.CloseDialog();
                            }));
                });

            MenuManager.ShowDialog(dialog);
        }
    }
}