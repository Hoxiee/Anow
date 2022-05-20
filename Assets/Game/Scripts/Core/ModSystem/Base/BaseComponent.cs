using Sirenix.OdinInspector;
using UnityEngine;

namespace Game.Scripts.Core.ModSystem.Base
{
    [System.Serializable]
    public abstract class BaseComponent
    {
        [field: FoldoutGroup("GENERAL"), SerializeField] public string Id { get; private set; }
        [field: FoldoutGroup("GENERAL"), ShowInInspector, ReadOnly] public string ModId { get; private set; }

        public void Load()
        {
            
            
            OnLoad();
        }

        public void Unload()
        {
            
            
            OnUnload();
        }

        public abstract void OnLoad();
        public abstract void OnUnload();

        [System.Serializable]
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
    }
}