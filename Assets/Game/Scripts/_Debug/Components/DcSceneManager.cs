using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.Scripts._Debug.Components
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Kato/DEBUG/Windows/Scene Manager", 38)]
    public class DcSceneManager : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private RectTransform content;
        [SerializeField] private Button buttonPrefab;

        private void OnEnable()
        {
            InstantiateButtons();
        }

        private void OnDisable()
        {
            DestroyButtons();
        }

        private void InstantiateButtons()
        {
            for (var i = 0; i < SceneManager.sceneCount; i++)
            {
                var sceneButton = Instantiate(buttonPrefab, content.transform);
                sceneButton.gameObject.SetActive(true);

                var sceneName = Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));

                sceneButton.GetComponentInChildren<TextMeshProUGUI>().SetText(sceneName);

                sceneButton.onClick.AddListener(() =>
                {
                    if (SceneManager.GetActiveScene().name != sceneName)
                    {
                        SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
                    }
                });
            }
        }

        private void DestroyButtons()
        {
            foreach (var button in content.GetComponentsInChildren<Button>())
            {
                Destroy(button.gameObject);
            }
        }
    }
}