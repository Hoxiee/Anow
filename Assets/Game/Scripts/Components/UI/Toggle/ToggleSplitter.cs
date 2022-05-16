using UnityEngine;
using UnityEngine.UI;

// ReSharper disable once CheckNamespace
namespace Game.Scripts.Components.UI.UIToggle
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Kato/UI/Toggle Splitter", 38)]
    [RequireComponent(typeof(Toggle))]
    public class ToggleSplitter : MonoBehaviour
    {
        [SerializeField] private Toggle.ToggleEvent toggleOn = new();
        [SerializeField] private Toggle.ToggleEvent toggleOff = new();

        private void Start()
        {
            GetComponent<Toggle>().onValueChanged.AddListener(OnValueChanged);
        }

        private void OnValueChanged(bool isOn)
        {
            if (isOn)
            {
                toggleOn?.Invoke(true);
            }
            else
            {
                toggleOff?.Invoke(false);
            }
        }
    }
}