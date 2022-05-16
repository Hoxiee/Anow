using Game.Scripts.Core.MenuManagement;
using Game.Scripts.UI.Menus.Character.Selection;
using Game.Scripts.UI.Menus.Mod;
using Game.Scripts.UI.Menus.Settings;
using UnityEngine.SceneManagement;
using Menu = Game.Scripts.Core.MenuManagement.Menu;

namespace Game.Scripts.UI.Menus.Main
{
    public class MainMenu : Menu
    {
        public void Button_Play()
        {
            MenuManager.Show<CharacterSelectionMenu>();
        }

        public void Button_Mods()
        {
            MenuManager.Show<ModMenu>();
        }

        public void Button_Editor()
        {
            SceneManager.LoadSceneAsync("ModEditor", LoadSceneMode.Single);
        }

        public void Button_Settings()
        {
            MenuManager.Show<SettingsMenu>();
        }

        public void Button_Exit()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
            #else
            UnityEngine.Application.Quit();
            #endif
        }
    }
}