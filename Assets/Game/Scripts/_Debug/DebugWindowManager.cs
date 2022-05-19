using System;
using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts._Debug
{
    [AddComponentMenu("Kato/DEBUG/Debug Window Manager", 38)]
    public class DebugWindowManager : MonoBehaviour
    {
        private static DebugWindowManager _instance;

        [Header("General")]
        [SerializeField] private bool activeInput = true;
        
        [FoldoutGroup("Window Selector"), SerializeField] private DebugWindow windowSelector;
        
        [FoldoutGroup("Windows"), SerializeField] private RectTransform windowContent;
        [FoldoutGroup("Windows"), SerializeField] private List<DebugWindow> windows;
        [FoldoutGroup("Window Selector"), ShowInInspector] private List<DebugWindow> _windowObjects;

        public static RectTransform WindowContent => _instance.windowContent;
        public static List<DebugWindow> Windows => _instance.windows;
        public static List<DebugWindow> WindowObjects => _instance._windowObjects;

        internal bool ActiveInput
        {
            get => activeInput;
            set
            {
                activeInput = value;
                if (activeInput) _inputOpenWindowsManager.Enable();
                else _inputOpenWindowsManager.Disable();
            }
        }

        private readonly InputAction _inputOpenWindowsManager = new();

        private void Awake()
        {
            if (_instance == false)
            {
                _instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            _inputOpenWindowsManager.AddBinding("<Keyboard>/backquote", "SlowTap(duration=0.2)");
            _inputOpenWindowsManager.AddBinding("<XInputController>/select", "SlowTap");

            _inputOpenWindowsManager.performed += delegate { ToggleWindowsManager(); };
        }

        private void OnDestroy()
        {
            _inputOpenWindowsManager.Dispose();
        }

        private void OnEnable()
        {
            ActiveInput = true;
        }

        private void OnDisable()
        {
            ActiveInput = false;
        }

        public static void ToggleWindowsManager(bool toggle)
        {
            _instance.windowSelector.gameObject.SetActive(toggle);
        }

        public static void ToggleWindowsManager()
        {
            ToggleWindowsManager(!_instance.windowSelector.gameObject.activeSelf);
        }

        public static bool ShowWindow(string windowID)
        {
            // var window = Windows.Find(pair =>
                // string.Equals(pair.Key, windowName, StringComparison.CurrentCultureIgnoreCase)).Value;

            var window = Windows.Find(w => 
                string.Equals(w.ID, windowID, StringComparison.CurrentCultureIgnoreCase));

            if (window == null) return false;

            if (window.SingleInstance)
            {
                if (WindowObjects.Find(x => x.ID == window.ID) != null) return false;
            }

            var windowObj = Instantiate(window, WindowContent);

            windowObj.transform.localScale = Vector3.zero;
            var tween = windowObj.transform.DOScale(Vector3.one, 0.25f);
            tween.onComplete += () => windowObj.gameObject.SetActive(true);

            WindowObjects.Add(windowObj);

            return true;
        }

        [Serializable]
        public struct WindowKeyValue
        {
            [SerializeField] private string key;
            [SerializeField] private DebugWindow value;

            public string Key => key;
            public DebugWindow Value => value;
        }
    }
}