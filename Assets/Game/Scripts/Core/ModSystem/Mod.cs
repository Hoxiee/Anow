using System.Collections.Generic;
using Game.Scripts.Core.ModSystem.Base;
using Sirenix.OdinInspector;
using UnityEngine;
using YamlDotNet.Serialization;

namespace Game.Scripts.Core.ModSystem
{
    [System.Serializable]
    public struct Mod
    {
        [field: SerializeField] public string Id { get; private set; }
        [field: ShowInInspector, ReadOnly, YamlIgnore, HideInEditorMode] public bool WasInitialized { get; private set; }

        [field: FoldoutGroup("GENERAL"), ShowIf("$Id"), SerializeField]
        public string Name { get; private set; }
        [field: FoldoutGroup("GENERAL"), ShowIf("$Id"), SerializeField]
        public string Version { get; private set; }
        [field: FoldoutGroup("GENERAL"), ShowIf("$Id"), SerializeField]
        public string GameVersion { get; private set; }
        [field: FoldoutGroup("GENERAL"), ShowIf("$Id"), SerializeField]
        public string Author { get; private set; }
        [field: FoldoutGroup("GENERAL"), ShowIf("$Id"), SerializeField]
        public string AuthorLink { get; private set; }
        [field: FoldoutGroup("GENERAL"), ShowIf("$Id"), SerializeField]
        public string FeedbackLink { get; private set; }
        [field: FoldoutGroup("GENERAL"), ShowIf("$Id"), SerializeField, MultiLineProperty]
        public string Description { get; private set; }
        [field: FoldoutGroup("GENERAL"), ShowIf("$Id"), SerializeField, YamlIgnore]
        public Sprite Icon { get; private set; }
        [field: FoldoutGroup("GENERAL"), ShowIf("@Id"), SerializeField, PropertySpace]
        public List<Sprite> Images { get; private set; }

        [field: FoldoutGroup("METADATA"), ShowIf("$Id"), ShowInInspector, ReadOnly, YamlIgnore]
        public string ModFolder { get; private set; }
        [field: FoldoutGroup("METADATA"), ShowIf("@!string.IsNullOrEmpty(Id) && Icon == null"), SerializeField, YamlMember(Alias = "icon")]
        public string IconPath { get; private set; }

        [field: FoldoutGroup("METADATA"), ShowIf("$Id"), SerializeField, YamlMember(Alias = "components")]
        public List<string> ComponentDirectories { get; private set; }
        [field: FoldoutGroup("METADATA"), ShowIf("$Id"), SerializeField, YamlIgnore]
        public List<BaseComponent.LoadingException> UnloadedComponents { get; private set; }

        public void Init()
        {
            Id = Id.ToLower();

            WasInitialized = true;
        }
    }
}