using System.Linq;
using System.Text;
using Game.Scripts.Core.Localization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts._Debug.Components
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Kato/DEBUG/Windows/Localization Manager", 38)]
    public class DcLocalizationManager : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private RectTransform localizationsContent;
        [SerializeField] private TextMeshProUGUI infoText;
        [Space]
        [SerializeField] private Button buttonPrefab;
        
        private void Start()
        {
            InstantiateButtons();
        }

        private void OnEnable()
        {
            UpdateLanguagesInfo();
        }

        public void Button_LoadAllKeys()
        {
            foreach (var language in GameLocalization.Languages.Where(language => language.Keys.Count == 0))
            {
                language.LoadKeys();
            }

            UpdateLanguagesInfo();
        }

        public void Button_ClearKeys()
        {
            GameLocalization.UpdateLanguage(GameLocalization.DefaultLanguage);
            
            foreach (var language in GameLocalization.Languages.Where(language =>
                language.Code != GameLocalization.DefaultLanguage))
            {
                language.Keys.Clear();
            }

            UpdateLanguagesInfo();
        }

        private void UpdateLanguagesInfo()
        {
            var info = new StringBuilder();

            info.AppendLine($"Current language: <color=yellow>{GameLocalization.CurrentLanguage.Code}</color>");

            foreach (var language in GameLocalization.Languages)
            {
                info.AppendLine($"{language.Name} ({language.Code}): <color=orange>{language.Keys.Count}</color>");
            }
            
            infoText.SetText(info);
        }

        private void InstantiateButtons()
        {
            foreach (var language in GameLocalization.Languages)
            {
                var langButton = Instantiate(buttonPrefab, localizationsContent);
                langButton.gameObject.SetActive(true);
                langButton.GetComponentInChildren<TextMeshProUGUI>().SetText($"{language.Name} ({language.Code})");

                langButton.onClick.AddListener(() =>
                {
                    if (GameLocalization.CurrentLanguage.Code == language.Code) return;

                    GameLocalization.UpdateLanguage(language.Code);
                    UpdateLanguagesInfo();
                });
            }
        }
    }
}