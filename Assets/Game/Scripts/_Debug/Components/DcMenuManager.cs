using System.Text.RegularExpressions;
using Game.Scripts.Core.MenuManagement;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts._Debug.Components
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Kato/DEBUG/Windows/Menu Manager", 38)]
    public class DcMenuManager : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private RectTransform content;
        [SerializeField] private Button buttonPrefab;

        private void OnEnable()
        {
            InstantiateButtons();
        }

        private void OnDisable()
        {
            DestroyButtons();
        }

        public void Button_CloseMenu()
        {
            if (MenuManager.HasOnScene)
            {
                if (MenuManager.CurrentMenu == null) return;
                
                MenuManager.CurrentMenu.Hide();
            }
        }

        public void Button_LastMenu()
        {
            if (MenuManager.HasOnScene && MenuManager.HasLast)
            {
                MenuManager.ShowLast();
            }
        }

        private void InstantiateButtons()
        {
            foreach (var menu in MenuManager.Menus)
            {
                var menuButton = Instantiate(buttonPrefab, content.transform);
                menuButton.gameObject.SetActive(true);
                menuButton.GetComponentInChildren<TextMeshProUGUI>()
                    .SetText(Regex.Replace(menu.GetType().Name, @"([A-Z])", @" $1").Replace(" Menu", ""));

                menuButton.onClick.AddListener(() =>
                {
                    if (MenuManager.CurrentMenu != null && MenuManager.CurrentMenu.GetType() == menu.GetType())
                    {
                        MenuManager.CurrentMenu.Hide();
                    }
                    else
                    {
                        MenuManager.Show(menu);
                    }
                });
            }
        }

        private void DestroyButtons()
        {
            foreach (var button in content.GetComponentsInChildren<Button>())
            {
                Destroy(button.gameObject);
            }
        }
    }
}