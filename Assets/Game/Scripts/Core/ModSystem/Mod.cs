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
        
        [field: Title("Data")]
        [field: FoldoutGroup("GENERAL"), SerializeField] public string Name { get; private set; }
        [field: FoldoutGroup("GENERAL"), SerializeField] public string Version { get; private set; }
        [field: FoldoutGroup("GENERAL"), SerializeField] public string GameVersion { get; private set; }
        [field: FoldoutGroup("GENERAL"), SerializeField] public string Author { get; private set; }
        [field: FoldoutGroup("GENERAL"), SerializeField] public string AuthorLink { get; private set; }
        [field: FoldoutGroup("GENERAL"), SerializeField] public string FeedbackLink { get; private set; }
        [field: FoldoutGroup("GENERAL"), SerializeField] public string Description { get; private set; }
        [field: FoldoutGroup("GENERAL"), SerializeField, YamlIgnore] public Sprite Icon { get; private set; }
        [field: FoldoutGroup("GENERAL"), SerializeField] public List<Sprite> Images { get; private set; }
        
        [field: Title("Paths")]
        [field: FoldoutGroup("GENERAL"), SerializeField] public string ModFolder { get; private set; }
        [field: FoldoutGroup("GENERAL"), SerializeField, YamlMember(Alias = "icon")] public string IconPath { get; private set; }

        // [field: FoldoutGroup("COMPONENTS")]
        // [field: SerializeField] public List<BaseComponent> Components { get; private set; }
        [field: FoldoutGroup("METADATA")]
        [field: SerializeField, YamlMember(Alias = "components")] public List<string> ComponentDirectories { get; private set; }
        [field: FoldoutGroup("METADATA")]
        [field: SerializeField] public List<BaseComponent.LoadingException> UnloadedComponents { get; private set; }

        public bool WasInitialized { get; private set; }

        public void Init()
        {
            Id = Id.ToLower();

            WasInitialized = true;
        }
    }
}