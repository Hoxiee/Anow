using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.Core.Localization.Components
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Kato/Game/Localization/Components/Localized Text", 36)]
    public sealed class LocalizedText : MonoBehaviour
    {
        [SerializeField] private string key;
        [Space]
        [SerializeField] private TextType textType;
        
        private void Start()
        {
            Localize();

            GameLocalization.LanguageUpdated += Localize;
        }

        private void OnDestroy()
        {
            GameLocalization.LanguageUpdated -= Localize;
        }

        internal void ChangeKey(string newKey)
        {
            key = newKey;
            
            Localize();
        }
        
        private void Localize()
        {
            var value = GameLocalization.GetStringByKey(key);
            
            if (string.IsNullOrEmpty(value) == false)
            {
                value = textType switch
                {
                    TextType.Lower => value.ToLowerInvariant(),
                    TextType.Upper => value.ToUpperInvariant(),
                    TextType.Normal => value,
                    _ => value
                };
                
                if (TryGetComponent<Text>(out var text))
                {
                    text.text = value;
                } 
                else if (TryGetComponent<TextMeshProUGUI>(out var textTMP))
                {
                    textTMP.SetText(value);
                }
                else
                {
                    Destroy(this);
                }
            }
        }

        private enum TextType
        {
            Normal,
            Lower,
            Upper
        }
    }
}