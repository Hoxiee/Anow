using Game.Scripts.Components.UI.Animations;
using UnityEngine;

namespace Game.Scripts.Components.UI.TabSystem
{
    [AddComponentMenu("Kato/UI/Tab System/TabButton Tweener", 38)]
    [RequireComponent(typeof(TabButton))]
    public class TabButtonUITweener : UITweener
    {
        private TabButton _tabButton;

        private void Awake()
        {
            _tabButton = GetComponent<TabButton>();

            SubscribeToButtonEvents();
        }

        private void SubscribeToButtonEvents()
        {
            _tabButton.TabEvents.OnTabSelected.AddListener(() => RunAnimation("Selected"));
            _tabButton.TabEvents.OnTabDeselected.AddListener(() => RollbackAnimation("Selected"));
            
            _tabButton.TabEvents.OnHighlighted.AddListener(() => RunAnimation("Highlighted"));
            _tabButton.TabEvents.OnHighlightCanceled.AddListener(() => RollbackAnimation("Highlighted"));
        }
    }
}