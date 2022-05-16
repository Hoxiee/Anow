using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace Game.Scripts._Debug
{
    public class DebugBehaviour : MonoBehaviour
    {
        private static DebugBehaviour _instance;

        [SerializeField] private GameObject eventSystemPrefab;
        
        public Canvas DebugCanvas { get; private set; }

        private void Awake()
        { 
            if (_instance == false)
            {
                _instance = this;
                transform.SetParent(null);
                DebugCanvas ??= GetComponentInChildren<Canvas>();
                
                DontDestroyOnLoad(_instance);
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            SceneManager.activeSceneChanged += delegate
            {
                if (EventSystem.current == null)
                {
                    Instantiate(eventSystemPrefab);
                }
            };
        }
    }
}