using System;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Game.Scripts.Core
{
    [DisallowMultipleComponent]
    public class GameSettings : MonoBehaviour
    {
        private static GameSettings _instance;

        #region Serialized fields

        [SerializeField] private bool loadFromPlayerPrefs = true;

        #if UNITY_STANDALONE
        [FoldoutGroup("GENERAL"), SerializeField] private bool _discordRP = true;
        #endif
        [FoldoutGroup("GENERAL"), SerializeField] private bool _fpsCounter;

        #if UNITY_STANDALONE
        [FoldoutGroup("GRAPHICS"), SerializeField] private FullScreenMode _displayMode = FullScreenMode.FullScreenWindow;
        [FoldoutGroup("GRAPHICS"), SerializeField] private Vector2 _resolution;
        [FoldoutGroup("GRAPHICS"), SerializeField] private bool _vsync;
        #else
        [FoldoutGroup("GRAPHICS"), ShowInInpector, ReadOnly] private Vector2 _resolution;
        #endif
        [FoldoutGroup("GRAPHICS"), SerializeField] private int _fps = 60;

        #endregion

        #region Properties

        #region - GENERAL
        #if UNITY_STANDALONE
        public static bool DiscordRP => _instance._discordRP;
        #endif
        public static bool FPSCounter => _instance._fpsCounter;
        #endregion

        #region - GRAPHICS
        #if UNITY_STANDALONE
        public static FullScreenMode DisplayMode => _instance._displayMode;
        #endif
        public static Vector2 Resolution => _instance._resolution;
        #if UNITY_STANDALONE
        public static bool VSync => _instance._vsync;
        #endif
        public static int FPS => _instance._fps;
        #endregion

        #endregion

        #region Actions

        #region - GENERAL
        #if UNITY_STANDALONE
        public static Action<bool> DiscordRPUpdated { get; set; }
        #endif
        public static Action<bool> FPSCounterUpdated { get; set; }
        #endregion

        #region - GRAPHICS
        #if UNITY_STANDALONE
        public static Action<FullScreenMode> DisplayModeUpdated { get; set; }
        public static Action<Vector2> ResolutionUpdated { get; set; }
        public static Action<bool> VSyncUpdated { get; set; }
        #endif
        public static Action<int> FPSUpdated { get; set; }
        #endregion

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
            else
            {
                SaveSettings();
            }

            InitSettings();
        }

        #endregion

        private static void InitSettings()
        {
        #if UNITY_STANDALONE
            _instance._displayMode = Screen.fullScreenMode;
            _instance._resolution = new Vector2(Screen.currentResolution.width, Screen.currentResolution.height);
        #endif
        }

        private static void LoadSettings()
        {
        #if UNITY_STANDALONE
            SetDiscordRP(PlayerPrefs.GetInt("settings.discordRP", DiscordRP ? 1 : 0) == 1);
        #endif
            SetFPSCounter(PlayerPrefs.GetInt("settings.fpsCounter", FPSCounter ? 1 : 0) == 1);
            
        #if UNITY_STANDALONE
            SetVSync(PlayerPrefs.GetInt("settings.vsync", VSync ? 1 : 0) == 1);
        #endif
            SetFPS(PlayerPrefs.GetInt("settings.fps", FPS));
        }

        private static void SaveSettings()
        {
            PlayerPrefs.SetInt("settings.discordRP", DiscordRP ? 1 : 0);
            PlayerPrefs.SetInt("settings.fpsCounter", FPSCounter ? 1 : 0);
            PlayerPrefs.SetInt("settings.vsync", VSync ? 1 : 0);
            PlayerPrefs.SetInt("settings.fps", FPS);
        }

        #region Updating settings methods

        #region - GENERAL
        #if UNITY_STANDALONE
        /// <summary>
        /// Setting up Discord Rich Presence
        /// </summary>
        /// <remarks>Available only for UNITY_STANDALONE.</remarks>
        /// <param name="enabled"></param>
        public static void SetDiscordRP(bool enabled)
        {
            _instance._discordRP = enabled;
            PlayerPrefs.SetInt("settings.discordRP", enabled ? 1 : 0);
            DiscordRPUpdated?.Invoke(enabled);
        }
        #endif
        
        /// <summary>
        /// Setting up FPS counter on the game screen
        /// </summary>
        /// <param name="enabled"></param>
        public static void SetFPSCounter(bool enabled)
        {
            _instance._fpsCounter = enabled;
            PlayerPrefs.SetInt("settings.fpsCounter", enabled ? 1 : 0);
            FPSCounterUpdated?.Invoke(enabled);
        }
        #endregion

        #region - GRAPHICS
        #if UNITY_STANDALONE
        /// <summary>
        /// Setting up the game display mode (FullScreenMode)
        /// </summary>
        /// <remarks>Available only for UNITY_STANDALONE.</remarks>
        /// <param name="screenMode">Windows, MaximizeWindow, FullScreenWindow, ExclusiveFullScreen</param>
        public static void SetDisplayMode(FullScreenMode screenMode)
        {
            _instance._displayMode = screenMode;
            Screen.fullScreenMode = screenMode;

            if (screenMode is FullScreenMode.FullScreenWindow or FullScreenMode.ExclusiveFullScreen)
            {
                var maxResolution = Screen.resolutions.Last();
                SetResolution(new Vector2(maxResolution.width, maxResolution.height));
            }
            
            DisplayModeUpdated?.Invoke(screenMode);
        }

        /// <summary>
        /// Setting the resolution of the game window from the available resolutions for the current screen
        /// </summary>
        /// <remarks>Available only for UNITY_STANDALONE.</remarks>
        /// <param name="resolution">Resolution in Vector2(width, height)</param>
        public static void SetResolution(Vector2 resolution)
        {
            foreach (var res in Screen.resolutions)
            {
                if (res.width != (int) resolution.x || res.height != (int) resolution.y) continue;

                Screen.SetResolution(res.width, res.height, DisplayMode);
                ResolutionUpdated?.Invoke(resolution);
                return;
            }
        }
        
        /// <summary>
        /// Setting the vertical synchronisation.
        /// </summary>
        /// <remarks>Available only for UNITY_STANDALONE.</remarks>
        /// <param name="enabled"></param>
        public static void SetVSync(bool enabled)
        {
            _instance._vsync = enabled;
            QualitySettings.vSyncCount = VSync ? 1 : 0;
            PlayerPrefs.SetInt("settings.vsync", enabled ? 1 : 0);
            VSyncUpdated?.Invoke(enabled);
        }
        #endif

        /// <summary>
        /// Setting the application's target framerate. Framerate must be a multiple of 2
        /// </summary>
        /// <param name="target"></param>
        public static void SetFPS(int target)
        {
            if (target % 2 != 0) return;
            if (target is <= 1 or >= 1001) return;
            
            _instance._fps = target;
            Application.targetFrameRate = target;
            PlayerPrefs.SetInt("settings.fps", target);
            FPSUpdated?.Invoke(target);
        }
        #endregion

        #endregion

        #region Utilities

#if UNITY_EDITOR && UNITY_STANDALONE
        private void OnValidate()
        {
            if (_displayMode is FullScreenMode.FullScreenWindow or FullScreenMode.ExclusiveFullScreen)
            {
                _resolution = new Vector2(Screen.currentResolution.width, Screen.currentResolution.height);
            }
        }
#endif
        
        #endregion
    }
}