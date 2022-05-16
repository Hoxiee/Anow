using System;
using UnityEngine;

namespace Game.Scripts.Core
{
    [DisallowMultipleComponent]
    public class GameSettings : MonoBehaviour
    {
        private static GameSettings _instance;

        #region Serialized fields

        [SerializeField] private bool loadFromPlayerPrefs = true;
        
        [Foldout("GENERAL")]
        [SerializeField] private bool _discordRP = true;
        [SerializeField] private bool _fpsCounter = false;

        [Foldout("GRAPHICS")]
        [SerializeField] private FullScreenMode _displayMode = FullScreenMode.FullScreenWindow;
        [SerializeField] private Vector2 _resolution = new(1920, 1080);
        [SerializeField] private bool _vsync = false;
        [SerializeField] private int _fps = 60;

        #endregion

        #region Properties

        // * GENERAL
        public static bool DiscordRP => _instance._discordRP;
        public static bool FPSCounter => _instance._fpsCounter;

        // * GRAPHICS
        public static FullScreenMode DisplayMode => _instance._displayMode;
        public static Vector2 Resolution => _instance._resolution;
        public static bool VSync => _instance._vsync;
        public static int FPS => _instance._fps;
        
        #endregion

        #region Actions

        public static Action<bool> DiscordRPUpdated { get; set; }
        public static Action<bool> FPSCounterUpdated { get; set; }

        #endregion
        
        #region MonoBehaviour

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                transform.SetParent(null);
                DontDestroyOnLoad(_instance);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            if (loadFromPlayerPrefs)
            {
                LoadSettings();
            }
        }

        #endregion
        
        private static void LoadSettings()
        {
            SetDiscordRP(PlayerPrefs.GetInt("settings_discordRP", 1) == 1);
            SetFPSCounter(PlayerPrefs.GetInt("settings_fpsCounter", 0) == 1);
        }

        #region Updating settings methods

        public static void SetDiscordRP(bool enable)
        {
            _instance._discordRP = enable;
            PlayerPrefs.SetInt("settings_discordRP", enable ? 1 : 0);
            DiscordRPUpdated?.Invoke(enable);
        }

        public static void SetFPSCounter(bool enable)
        {
            _instance._fpsCounter = enable;
            PlayerPrefs.SetInt("settings_fpsCounter", enable ? 1 : 0);
            FPSCounterUpdated?.Invoke(enable);
        }
        
        #endregion

        #region Utilities

        
        
        #endregion
    }
}