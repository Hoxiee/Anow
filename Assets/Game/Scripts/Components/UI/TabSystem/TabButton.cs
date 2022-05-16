using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Game.Scripts.Components.UI.TabSystem
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Kato/UI/Tab System/Tab Button", 38)]
    public class TabButton : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
    {
        [Header("General")]
        [SerializeField] private bool interactable = true;
        [SerializeField] private TabGroup tabGroup;
        [Space]
        [SerializeField] private Events events;

        public bool Interactable => interactable;
        public Events TabEvents => events;

        private void Start()
        {
            tabGroup ??= GetComponentInParent<TabGroup>();
            
            tabGroup.Subscribe(this);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (interactable == false || tabGroup.SelectedTab == this) return;
            
            events.OnHighlighted?.Invoke();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (interactable == false) return;
            
            tabGroup.SelectTab(this);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (interactable == false || tabGroup.SelectedTab == this) return;
            
            events.OnHighlightCanceled?.Invoke();
        }

        public void Select()
        {
            events.OnTabSelected?.Invoke();
        }

        public void Deselect()
        {
            events.OnTabDeselected?.Invoke();
        }

        [Serializable]
        public struct Events
        {
            [Header("Selection events")]
            public UnityEvent OnTabSelected;
            public UnityEvent OnTabDeselected;
            
            [Header("Highlight events")]
            public UnityEvent OnHighlighted;
            public UnityEvent OnHighlightCanceled;
        }
    }
}