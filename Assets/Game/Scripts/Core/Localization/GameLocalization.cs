using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using YamlDotNet.Serialization;
#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif

namespace Game.Scripts.Core.Localization
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Kato/Game/Localization/Game Localization", 36)]
    public class GameLocalization : MonoBehaviour
    {
        private static GameLocalization _instance;

        [SerializeField] private bool loadFromPlayerPrefs = true;
        [Space]
        [SerializeField] private string defaultLanguage = "en";
        [SerializeField] private Language currentLanguage;

        public static Action LanguageUpdated;

        public static List<Language> Languages { get; } = new();

        public static string DefaultLanguage => _instance.defaultLanguage;
        public static Language CurrentLanguage
        {
            get => _instance.currentLanguage;
            private set => _instance.currentLanguage = value;
        }

        private void Awake()
        {
            if (_instance == false)
            {
                _instance = this;
                transform.SetParent(null);
                DontDestroyOnLoad(_instance);
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            LoadLanguages(false);

            string language;
            if (loadFromPlayerPrefs)
            {
                language = PlayerPrefs.GetString("language", DefaultLanguage);
                
                if (string.IsNullOrEmpty(Languages.Find(lang => lang.Code == language).Code))
                {
                    Debug.LogError($"[LOCALIZATION] Language \"{language}\" not found");
                    language = DefaultLanguage;
                }
            }
            else
            {
                language = DefaultLanguage;
            }

            UpdateLanguage(language);
        }

        public static void UpdateLanguage(string language)
        {
            language = language.ToLower();

            if (language == CurrentLanguage.Code) return;

            var languageIndex = Languages.Select(lang => lang.Code).Contains(language)
                ? Languages.FindIndex(lang => lang.Code == language)
                : Languages.FindIndex(lang => lang.Code == DefaultLanguage.ToLower());

            if (Languages == null) return;

            if (Languages[languageIndex].Keys.Count == 0)
            {
                var lang = Languages[languageIndex];
                lang.LoadKeys();
                Languages[languageIndex] = lang;
            }

            CurrentLanguage = Languages[languageIndex];

            PlayerPrefs.SetString("language", CurrentLanguage.Code);

            LanguageUpdated?.Invoke();
        }

        public static List<string> GetLanguageNames()
        {
            return Languages.Select(lang => lang.Name).ToList();
        }

        public static List<string> GetLanguageCodes()
        {
            return Languages.Select(lang => lang.Code).ToList();
        }

        public static string GetStringByKey(string key)
        {
            if (string.IsNullOrEmpty(CurrentLanguage.Code) || CurrentLanguage.Keys == null) return null;
            
            var value = CurrentLanguage.Keys.ContainsKey(key)
                ? CurrentLanguage.GetString(key)
                : Languages.Find(lang => lang.Code == DefaultLanguage.ToLower()).GetString(key);

            return value;
        }

        private static void LoadLanguages(bool loadKeys = true)
        {
            foreach (var langFile in new DirectoryInfo(Path.Combine(Application.streamingAssetsPath, "Localization"))
                .GetFiles("*.yaml"))
            {
                var lang = LoadLanguage(langFile, loadKeys);

                if (string.IsNullOrEmpty(lang.Code) == false && lang.Keys != null)
                {
                    Languages.Add(lang);
                }
            }
        }

        private static Language LoadLanguage(FileSystemInfo langFile, bool loadKeys = true)
        {
            var loadedLanguage = new Language(Path.GetFileNameWithoutExtension(langFile.Name), langFile.FullName);
            
            if (loadKeys || loadedLanguage.Code == CurrentLanguage.Code || loadedLanguage.Code == DefaultLanguage.ToLower())
            {
                loadedLanguage.LoadKeys();
            }
            loadedLanguage.LoadName();

            return loadedLanguage;
        }

        [Serializable]
        public struct Language
        {
#if ODIN_INSPECTOR
            [field: ShowInInspector, ReadOnly] public string Code { get; private set; }
            [field: ShowInInspector, ReadOnly] public string Name { get; private set; }
#else
            [field: SerializeField] public string Code { get; private set; }
            [field: SerializeField] public string Name { get; private set; }
#endif

            public Dictionary<string, string> Keys { get; private set; }

            private readonly string _languageFile;

            public Language(string code, string languageFile)
            {
                Code = code;
                Name = string.Empty;
                Keys = new Dictionary<string, string>();

                _languageFile = languageFile;
            }

            public void LoadName()
            {
                if (string.IsNullOrEmpty(_languageFile)) return;

                Name = Regex.Match(File.ReadAllLines(_languageFile).First(), @"^#+[ ]*([^\s].+?)\s*$").Groups[1].Value;

                if (string.IsNullOrEmpty(Name))
                {
                    Name = Code;
                }
            }

            public void LoadKeys()
            {
                if (string.IsNullOrEmpty(_languageFile)) return;

                // Keys = YamlDeserializer.TryDeserialize<Dictionary<string, string>>(
                //     new FileInfo(_languageFile).OpenText());

                Keys = new DeserializerBuilder()
                    .IgnoreUnmatchedProperties()
                    .Build()
                    .Deserialize<Dictionary<string, string>>(new FileInfo(_languageFile).OpenText());
            }

            public string GetString(string key)
            {
                var value = Keys != null
                    ? Keys.ContainsKey(key)
                        ? Keys[key]
                        : null
                    : null;

                #if UNITY_EDITOR
                if (value == null)
                {
                    Debug.LogWarning($"[{Code}] Key <color=yellow>{key}</color> cannot exists");
                }
                #endif

                return value;
            }
        }
    }
}