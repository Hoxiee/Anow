using System.Collections.Generic;
using UnityEngine;
using YamlDotNet.Serialization;

namespace Game.Scripts.Core.ModSystem
{
    [System.Serializable]
    public struct Mod
    {
        #region GENERAL PROPERTY
        [field: Header("General")]
        [field: SerializeField] public string Id { get; private set; }
        [field: SerializeField] public string Name { get; private set; }
        [field: SerializeField] public string Version { get; private set; }
        [field: SerializeField] public string GameVersion { get; private set; }
        [field: SerializeField] public string Author { get; private set; }
        [field: SerializeField] public string AuthorLink { get; private set; }
        [field: SerializeField] public string FeedbackLink { get; private set; }
        [field: SerializeField] public string Description { get; private set; }
        [field: SerializeField] public List<Sprite> Images { get; private set; }
        [field: SerializeField] [YamlIgnore] public Sprite Icon { get; private set; }
        #endregion

        #region ACCESSORY PROPRTIES
        [field: Header("Paths")]
        [field: SerializeField] public string ModFolder { get; private set; }
        [field: SerializeField, YamlMember(Alias = "icon")] public string IconPath { get; private set; }

        [field: Header("Components")]
        [field: SerializeField, YamlMember(Alias = "components")] public List<string> ComponentDirectories { get; private set; }
        [field: SerializeField] public List<BaseComponent.LoadingException> UnloadedComponents { get; private set; }
        #endregion

        public bool WasInitialized { get; private set; }

        public void Init()
        {
            Id = Id.ToLower();

            WasInitialized = true;
        }
    }
}