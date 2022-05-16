using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.Scripts._Debug.Components
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Kato/DEBUG/Windows/Debug Window Selector", 38)]
    public class DcDebugWindowSelector : MonoBehaviour
    {
        [Header("General")]
        [SerializeField] private bool closeAfterButtonClicked;
        
        [Header("Components")]
        [SerializeField] private RectTransform buttonContent;
        [SerializeField] private Button buttonPrefab;

        private void Start()
        {
            InstantiateButtons();

            var input = new InputAction("", InputActionType.Button, "<Keyboard>/escape");
            input.Enable();
            input.performed += _ => DebugWindowManager.ToggleWindowsManager(false);
            
            SceneManager.activeSceneChanged += (_, _) => DestroyAndInstantiate();
        }

        private void InstantiateButtons()
        {
            foreach (var window in DebugWindowManager.Windows)
            {
                var windowButton = Instantiate(buttonPrefab, buttonContent.transform);
                windowButton.gameObject.SetActive(true);
                windowButton.GetComponentInChildren<TextMeshProUGUI>().SetText(window.ID);

                windowButton.onClick.AddListener(() =>
                {
                    DebugWindowManager.ShowWindow(window.ID);

                    if (closeAfterButtonClicked)
                    {
                        DebugWindowManager.ToggleWindowsManager(false);
                    }
                });
            }
        }

        private void DestroyButtons()
        {
            foreach (var button in buttonContent.GetComponentsInChildren<Button>())
            {
                Destroy(button.gameObject);
            }
        }

        private void DestroyAndInstantiate()
        {
            DestroyButtons();
            InstantiateButtons();
        }
    }
}