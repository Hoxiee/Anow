using UnityEngine;

namespace Game.Scripts.Core.ModSystem.Loaders
{
    [DisallowMultipleComponent]
    public class ModLoader : MonoBehaviour
    {
        private static ModLoader _instance;
        
        [SerializeField] private bool loadMods = true; 
        [Space]
        [SerializeField] private ModStorageSo modStorage;

        public static ModStorageSo ModStorage => _instance.modStorage;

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

            if (loadMods)
            {
                LoadAllMods();
            }
        }

        public static void LoadAllMods()
        {
            
        }

        public static void UnloadAllMods()
        {
            
        }

        public static void Load(string modName)
        {
            
        }

        public static void Unload(string modName)
        {
            
        }
    }
}