using UnityEngine;
using UnityEngine.UI;

// ReSharper disable once CheckNamespace
namespace Game.Scripts.Components.UI.UIToggle
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Kato/UI/Toggle Visualization", 38)]
    [RequireComponent(typeof(Toggle))]
    public class ToggleVisualization : MonoBehaviour
    {
        [Header("Display Objects")]
        [SerializeField] private GameObject onDisplay;
        [SerializeField] private GameObject offDisplay;

        private bool _isOn;

        private bool IsOn
        {
            set
            {
                if (_isOn == value) return;
                
                _isOn = value;
                UpdateDisplay();
            }
        }

        private void Start()
        {
            GetComponent<Toggle>().onValueChanged.AddListener(value => IsOn = value);
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            onDisplay.SetActive(_isOn);
            offDisplay.SetActive(!_isOn);
        }
    }
}