using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Game.Scripts.Core.ModSystem.Components;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Game.Scripts.Core.ModSystem
{
    [Serializable]
    public class Mod
    {
        #region General property

        [field: HorizontalGroup]
        [field: SerializeField]
        public string Id { get; private set; }

        [field: HorizontalGroup(Width = 0.05f), HideLabel]
        [field: ShowInInspector, ReadOnly]
        public bool Enabled { get; private set; }

        [field: ShowInInspector, ReadOnly]
        public bool Verified { get; private set; }
        
        [field: HideInEditorMode]
        [field: ShowInInspector, ReadOnly]
        public bool Initialized { get; private set; }

        #endregion

        #region Property Group -> GENERAL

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
        [field: SerializeField]
        public Sprite Icon { get; private set; }

        [field: FoldoutGroup("GENERAL"), ShowIf("@Id")]
        [field: PreviewField(ObjectFieldAlignment.Center, Height = 128), PropertySpace]
        [field: ListDrawerSettings(NumberOfItemsPerPage = 1, DraggableItems = false)]
        [field: SerializeField]
        public List<Sprite> Images { get; private set; } = new();

        #endregion

        #region Property Group -> COMPONENTS

        [field: FoldoutGroup("COMPONENTS"), ShowIf("$Id")]
        [field: SerializeField]
        public List<CharacterComponent> Characters { get; private set; }
        
        [field: FoldoutGroup("COMPONENTS"), ShowIf("$Id")]
        [field: SerializeField]
        public List<EnemyComponent> Enemies { get; private set; }

        #endregion

        #region Property Group -> METADATA

        [field: FoldoutGroup("METADATA"), ShowIf("$Id")]
        [field: ShowInInspector, ReadOnly]
        public string HashSum { get; private set; }

        [field: FoldoutGroup("METADATA"), ShowIf("$Id")]
        [field: ShowInInspector, ReadOnly]
        public Dictionary<string, string[]> ComponentLoadingData { get; private set; }

        [field: FoldoutGroup("METADATA"), ShowIf("$Id")]
        [field: ShowInInspector, ReadOnly]
        public List<LoadingException> UnloadedComponents { get; private set; } = new();

        #endregion

        public bool Verify(string hashSum)
        {
            Verified = HashSum == hashSum;

            return Verified;
        }

        public bool Enable()
        {
            if (Initialized == false)
            {
                LoadComponents();

                if (Initialized == false)
                {
                    Debug.LogError($"[MOD LOADER][ERROR]({Id}) Mod is not initialized.");

                    return false;
                }
            }
            
            Enabled = true;

            return true;
        }

        public void Disable()
        {
            if (Initialized == false) return;

            Enabled = false;
        }

        private void LoadComponents()
        {
            Initialized = true;
        }

        public void AddComponent<T>(T component)
        {
            switch (component)
            {
                case CharacterComponent c:
                    Characters.Add(c);
                    break;
                case EnemyComponent c:
                    Enemies.Add(c);
                    break;
                default:
                    break;
            }
        }

        public void AddIconIfNull(Sprite icon)
        {
            if (icon == null || Icon != null) return;
            
            Icon = icon;
        }

        [Serializable]
        public struct LoadingException
        {
            [field: SerializeField] public string Path { get; }
            [field: SerializeField] public string Description { get; }

            public LoadingException(string path, string description)
            {
                Path = path;
                Description = description;
            }
        }

        public sealed class Builder
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public string Version { get; set; }
            public string[] GameVersions { get; set; }
            public string Author { get; set; }
            public string AuthorLink { get; set; }
            public string FeedbackLink { get; set; }
            public string Description { get; set; }
            public Dictionary<string, string[]> Components { get; set; }

            public Mod Build(string modFile = null)
            {
                #region Verification

                if (!Regex.IsMatch(Id, @"^[a-zA-Z]([a-zA-Z0-9]*_?[a-zA-Z0-9]+)*$"))
                {
                    Debug.LogError($"[MOD LOADER][ERROR]({Id}) Mod ID is incorrect");

                    return null;
                }

                if (string.IsNullOrEmpty(Version))
                {
                    Debug.LogError($"[MOD LOADER][ERROR]({Id}) Mod version is empty");

                    return null;
                }

                if (GameVersions.Length == 0 || !GameVersions.Contains(Application.version))
                {
                    Debug.LogError($"[MOD LOADER][ERROR]({Id}) Mod is incompatible with this version of game ({Application.version})");

                    return null;
                }

                #endregion

                var mod = new Mod
                {
                    Id = Id.ToLower(),
                    Name = Name,
                    Version = Version.ToLower(),
                    GameVersions = GameVersions,
                    Author = string.IsNullOrEmpty(Author) 
                        ? "Unknown" 
                        : Author,
                    AuthorLink = AuthorLink ?? "",
                    FeedbackLink = FeedbackLink ?? "",
                    Description = Description ?? "",
                    ComponentLoadingData = Components,
                    HashSum = modFile != null && File.Exists(Path.Combine(ModSystemConfig.ModDirectory, modFile))
                        ? ModLoader.ComputeMD5CheckSum(Path.Combine(ModSystemConfig.ModDirectory, modFile))
                        : null
                };

                return mod;
            }
        }
    }
}