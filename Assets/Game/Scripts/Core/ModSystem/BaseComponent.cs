using UnityEngine;

namespace Game.Scripts.Core.ModSystem
{
    [System.Serializable]
    public abstract class BaseComponent
    {
        [field: SerializeField] public string Id { get; private set; }
        [field: SerializeField] public string ModId { get; private set; }

        [System.Serializable]
        public class LoadingException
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