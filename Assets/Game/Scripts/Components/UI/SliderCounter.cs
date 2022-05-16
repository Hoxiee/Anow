using System;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.Components.UI
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Kato/UI/Slider Counter", 38)]
    [RequireComponent(typeof(Text))]
    public class SliderCounter : MonoBehaviour
    {
        [SerializeField] private SliderCounterType type;
        [SerializeField] private Slider slider;

        private Text _text;

        private void Awake()
        {
            _text = GetComponent<Text>();

            if (slider == null)
            {
                throw new UnityException("Slider not declared");
            }

            OnValueChanged(slider.value);
            
            slider.onValueChanged.AddListener(OnValueChanged);
        }

        private void OnValueChanged(float value)
        {
            _text.text = type switch
            {
                SliderCounterType.Decimal => $"{value}",
                SliderCounterType.Percent => $"{value / slider.maxValue:P0}",
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        private enum SliderCounterType
        {
            Decimal,
            Percent
        }
    }
}