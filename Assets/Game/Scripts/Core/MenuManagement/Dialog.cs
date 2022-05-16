using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.Core.MenuManagement
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public class Dialog : MonoBehaviour
    {
        [Header("UI Components")]
        [SerializeField] private Text headerText;
        [SerializeField] private Text messageText;
        [Space]
        [SerializeField] private Button buttonTemplate;
        [SerializeField] private RectTransform buttonLayout;

        internal static Color ColorNormal => new Color32(254, 224, 188, 255);
        internal static Color ColorConfirm => new Color32(219, 254, 188, 255);
        internal static Color ColorCancel => new Color32(254, 198, 188, 255);

        public void Init(DialogData data)
        {
            var rectTransform = GetComponent<RectTransform>();
            
            if (data.DialogSize != Vector2.zero)
            {
                rectTransform.sizeDelta = data.DialogSize;
            }
            
            headerText.text = data.Header;
            messageText.text = data.Message;

            foreach (var button in data.Buttons)
            {
                var buttonObj = Instantiate(buttonTemplate, buttonLayout);

                buttonObj.gameObject.SetActive(true);
                buttonObj.GetComponentInChildren<Text>().text = button.Text;
                buttonObj.targetGraphic.color = button.Color;
                buttonObj.onClick.AddListener(() => button.Callback());
            }
        }

        public readonly struct DialogData
        {
            public string Header { get; }
            public string Message { get; }
            public Vector2 DialogSize { get; }
            public List<DialogButton> Buttons { get; }

            public DialogData(string header, string message, Vector2 dialogSize = new())
            {
                Header = header;
                Message = message;
                DialogSize = dialogSize;
                Buttons = new List<DialogButton>();
            }

            public DialogData AddButton(string text, Color color, Action callback)
            {
                if (Buttons.Count >= 10) return this;
                
                Buttons.Add(new DialogButton(text, color, callback));

                return this;
            }

            public readonly struct DialogButton
            {
                public string Text { get; }
                public Color Color { get; }
                public Action Callback { get; }

                public DialogButton(string text, Color color, Action callback)
                {
                    Text = text;
                    Color = color;
                    Callback = callback;
                }
            }
        }
    }
}