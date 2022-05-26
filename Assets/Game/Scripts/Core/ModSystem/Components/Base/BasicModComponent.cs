using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Game.Scripts.Core.Localization;
using Sirenix.OdinInspector;
using UnityEngine;
using YamlDotNet.Serialization;

namespace Game.Scripts.Core.ModSystem.Components.Base
{
    [System.Serializable]
    public abstract class BasicModComponent
    {
        #region General Property

        [field: HorizontalGroup(Width = 0.3f), HideLabel, SuffixLabel(":")]
        [field: ShowInInspector, ReadOnly] [YamlIgnore]
        public string ModId { get; private set; } = string.Empty;
        
        [field: HorizontalGroup, HideLabel]
        [field: SerializeField]
        public string Id { get; private set; }

        [field: HorizontalGroup(Width = 0.05f), HideLabel]
        [field: ShowInInspector, ReadOnly] [YamlIgnore]
        public bool Enabled { get; private set; }

        [field: HideInEditorMode]
        [field: ShowInInspector, ReadOnly] [YamlIgnore]
        public bool Initialized { get; protected set; }

        [FoldoutGroup("DATA")]
        [field: SerializeField] [YamlIgnore]
        public Sprite Icon { get; protected set; } = null;

        [FoldoutGroup("DATA")]
        [field: SerializeField]
        public Dictionary<string, Dictionary<string, string>> Localization { get; protected set; }

        #endregion

        public string FullId => $"{ModId}:{Id}";

        public void Init(string modId, Sprite icon = null)
        {
            if (!BasicModInitialization(modId, icon)) return;

            Initialized = OnInit();
        }

        public bool Enable()
        {
            if (Initialized == false)
            {
                Debug.LogError($"[COMPONENT LOADER][ERROR]({FullId}) Component is not initialized");

                return false; 
            }

            Enabled = OnEnable();

            return Enabled;
        }

        public bool Disable()
        {
            if (Initialized == false)
            {
                Debug.LogError($"[COMPONENT LOADER][ERROR]({FullId}) Component is not initialized");

                return false; 
            }

            Enabled = OnDisable();

            return Enabled;
        }

        public bool BasicModInitialization(string modId, Sprite icon = null)
        {
            if (Initialized) return false;

            ModId = modId;
            Localization ??= new Dictionary<string, Dictionary<string, string>>();

            if (!Regex.IsMatch(Id, @"^[a-zA-Z]([a-zA-Z0-9]*_?[a-zA-Z0-9]+)*$"))
            {
                Debug.LogError($"[COMPONENT LOADER][ERROR]({ModId}:{Id}) Component ID is incorrect");

                return false;
            }

            Id = Id.ToLower();

            if (string.IsNullOrEmpty(ModId))
            {
                Debug.LogError($"[COMPONENT LOADER][ERROR]({ModId}:{Id}) Component ModId is empty");

                return false;
            }

            return true;
        }
        
        public string GetLocalizedString(string key)
        {
            if (Localization == null)
            {
                return $"{ModId}:{Id}:key:{key}";
            }

            if (Localization.ContainsKey(GameLocalization.CurrentLanguage.Code))
            {
                if (GameLocalization.CurrentLanguage.Keys.ContainsKey(key))
                {
                    return GameLocalization.GetStringByKey(key);
                }
            }
            else if (Localization.ContainsKey(GameLocalization.DefaultLanguage))
            {
                if (Localization[GameLocalization.DefaultLanguage].ContainsKey(key))
                {
                    return Localization[GameLocalization.DefaultLanguage][key];
                }
            }
            else if (Localization.FirstOrDefault().Value != null && Localization.First().Value.ContainsKey(key))
            {
                return Localization.First().Value[key];
            }

            return $"{ModId}:{Id}:key:{key}";
        }

        protected virtual bool OnInit() => true;
        protected virtual bool OnEnable() => true;
        protected virtual bool OnDisable() => true;
    }
}