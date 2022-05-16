using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game.Scripts.Core.MenuManagement.UI
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public class MenuButtonBack : MonoBehaviour
    {
        [SerializeField] private bool activeInput;
        [SerializeField] private InputAction inputBack;

        internal bool ActiveInput
        {
            get => activeInput;
            set
            {
                activeInput = value;
                if (activeInput) inputBack.Enable();
                else inputBack.Disable();
            }
        }

        private void Awake()
        {
            var button = GetComponent<Button>();
            
            button.onClick.AddListener(Back);

            if (inputBack != null)
            {
                inputBack.performed += delegate { Back(); };
            }
        }

        private void OnEnable()
        {
            ActiveInput = true;
        }

        private void OnDisable()
        {
            ActiveInput = false;
        }

        private static void Back()
        {
            if (MenuManager.HasOnScene)
            {
                MenuManager.ShowLast();
            }
        }
    }
}