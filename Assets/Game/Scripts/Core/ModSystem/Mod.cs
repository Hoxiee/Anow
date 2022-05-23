using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Game.Scripts.Core.ModSystem.Base;
using Sirenix.OdinInspector;
using UnityEngine;
using YamlDotNet.Serialization;

namespace Game.Scripts.Core.ModSystem
{
    [System.Serializable]
    public class Mod
    {
        #region GENERAL DATA

        [field: HorizontalGroup, SerializeField]
        public string Id { get; private set; }

        [field: HorizontalGroup(Width = 0.05f), ShowInInspector, ReadOnly, HideLabel] [YamlIgnore]
        public bool Enabled { get; private set; }

        [field: ShowInInspector, ReadOnly] [YamlIgnore]
        public bool Verified { get; private set; }
        
        [field: ShowInInspector, ReadOnly, HideInEditorMode] [YamlIgnore]
        public bool Initialized { get; private set; }

        #endregion

        #region GROUP GENERAL

        [field: FoldoutGroup("GENERAL"), ShowIf("$Id")]
        [field: SerializeField]
        public string Name { get; private set; }

        [field: FoldoutGroup("GENERAL"), ShowIf("$Id")]
        [field: SerializeField] 
        public string Version { get; private set; }

        [field: FoldoutGroup("GENERAL"), ShowIf("$Id")]
        [field: SerializeField]
        public string[] GameVersions { get; private set; }

        [field: FoldoutGroup("GENERAL"), ShowIf("$Id")]
        [field: SerializeField]
        public string Author { get; private set; }

        [field: FoldoutGroup("GENERAL"), ShowIf("$Id")]
        [field: SerializeField]
        public string AuthorLink { get; private set; }

        [field: FoldoutGroup("GENERAL"), ShowIf("$Id")]
        [field: SerializeField]
        public string FeedbackLink { get; private set; }

        [field: FoldoutGroup("GENERAL"), ShowIf("$Id")]
        [field: SerializeField, MultiLineProperty]
        public string Description { get; private set; }

        [field: FoldoutGroup("GENERAL"), ShowIf("$Id")]
        [field: SerializeField] [YamlIgnore]
        public Sprite Icon { get; private set; }

        [field: FoldoutGroup("GENERAL"), ShowIf("@Id"), PropertySpace,
                PreviewField(ObjectFieldAlignment.Center, Height = 128), 
                ListDrawerSettings(NumberOfItemsPerPage = 1, DraggableItems = false)]
        [field: SerializeField] [YamlIgnore]
        public List<Sprite> Images { get; private set; } = new();

        #endregion

        #region GROUP METADATA

        [field: FoldoutGroup("METADATA"), ShowIf("$Id")]
        [field: ShowInInspector, ReadOnly] [YamlIgnore]
        public string ModFile { get; private set; }

        [field: FoldoutGroup("METADATA"), ShowIf("$Id")]
        [field: ShowInInspector, ReadOnly] [YamlIgnore]
        public string HashSum { get; private set; }

        [field: FoldoutGroup("METADATA"), ShowIf("$Id")]
        [field: ShowInInspector, ReadOnly] [YamlMember(Alias = "components")]
        public Dictionary<string, string[]> ComponentLoadingData { get; private set; }

        [field: FoldoutGroup("METADATA"), ShowIf("$Id")]
        [field: ShowInInspector, ReadOnly] [YamlIgnore]
        public List<BaseComponent.LoadingException> ComponentsWithExceptions { get; private set; } = new();

        #endregion

        public void Init(string modFile, string hashSum, string verificationHashSum = null)
        {
            if (Initialized) return;

            Initialized = VerifyModData();

            if (!Initialized) return;
            
            ModFile = modFile;
            HashSum = hashSum;
            Verified = hashSum == verificationHashSum;
        }

        public bool Enable()
        {
            if (Initialized == false)
            {
                Debug.LogError($"[MOD LOADER][ERROR]({Id}) Mod is not initialized.");

                return false;
            }

            LoadComponents();

            Enabled = true;

            return true;
        }

        public void Disable()
        {
            if (Initialized == false) return;

            UnloadComponents();

            Enabled = false;
        }

        public void AddIconIfNull(Sprite icon)
        {
            if (icon == null || Icon != null) return;
            
            Icon = icon;
        }

        // TODO: Make async
        private void LoadComponents()
        {
            
        }

        // TODO: Make async
        private void UnloadComponents()
        {
            
        }

        #region Helpers
        
        private bool VerifyModData()
        {
            // * ID verification
            if (!Regex.IsMatch(Id, @"^[a-zA-Z]([a-zA-Z0-9]*_?[a-zA-Z0-9]+)*$"))
            {
                #if UNITY_EDITOR
                Debug.LogError($"[MOD LOADER][ERROR]({Id}) Mod ID is incorrect");
                #endif

                return false;
            }

            Id = Id.ToLower();

            // * Version verification
            if (string.IsNullOrEmpty(Version))
            {
                #if UNITY_EDITOR
                Debug.LogError($"[MOD LOADER][ERROR]({Id}) Mod version is empty");
                #endif

                return false;
            }

            // * Game Version verification
            if (GameVersions.Length == 0 || GameVersions.Contains(Application.version))
            {
                #if UNITY_EDITOR
                Debug.LogError($"[MOD LOADER][ERROR]({Id}) The mod is incompatible with this version of the game ({Application.version})");
                #endif

                return false;
            }

            return true;
        }
        
        #endregion
    }
}