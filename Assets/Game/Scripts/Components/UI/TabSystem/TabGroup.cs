using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Scripts.Components.UI.TabSystem
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Kato/UI/Tab System/Tab Group", 38)]
    public class TabGroup : MonoBehaviour
    {
        [Header("General")]
        [SerializeField] private TabSelection tabSelection;
        [SerializeField] private bool resetOnDisable;
        [SerializeField] private bool wrapping;
        [SerializeField] private bool allowOFF;
        
        [Header("Info")]
        [SerializeField] private TabSystem.TabButton selectedTab;
        [SerializeField] private List<TabSystem.TabButton> tabButtons = new();

        public TabSystem.TabButton SelectedTab => selectedTab;

        private void OnEnable()
        {
            if (resetOnDisable && selectedTab == null)
            {
                SelectFirstInteractableTab();
            }
        }

        private void OnDisable()
        {
            if (resetOnDisable)
            {
                DeselectAllTabs();
            }
        }

        private void Start()
        {
            tabButtons = GetComponentsInChildren<TabSystem.TabButton>().Where(tab => tab.gameObject.activeSelf).ToList();
            
            SelectFirstInteractableTab();
        }

        public void Subscribe(TabSystem.TabButton button)
        {
            if (tabButtons.Contains(button) == false)
            {
                tabButtons.Add(button);
            }
            else
            {
                return;
            }

            if (tabSelection != TabSelection.None && button.Interactable && selectedTab == null)
            {
                SelectTab(button);
                return;
            }
            
            button.Deselect();
        }

        public void SelectNextTab()
        {
            var currentTabIndex = tabButtons.FindIndex(tab => tab == selectedTab);

            var nextTabIndex = currentTabIndex < tabButtons.Count - 1 
                ? currentTabIndex + 1 : wrapping 
                    ? 0 : currentTabIndex;

            if (currentTabIndex != nextTabIndex)
            {
                for (var i = 0; i < tabButtons.Count - 1; i++)
                {
                    if (tabButtons[nextTabIndex].Interactable) break;

                    nextTabIndex = nextTabIndex < tabButtons.Count - 1 
                        ? nextTabIndex + 1 : wrapping
                            ? 0 : currentTabIndex;

                    if (nextTabIndex == currentTabIndex) return;
                }

                selectedTab.Deselect();
                selectedTab = tabButtons[nextTabIndex];
                selectedTab.Select();
            }
        }

        public void SelectPreviousTab()
        {
            var currentTabIndex = tabButtons.FindIndex(tab => tab == selectedTab);

            var nextTabIndex = currentTabIndex > 0
                ? currentTabIndex - 1 : wrapping
                    ? tabButtons.Count - 1 : currentTabIndex;

            if (currentTabIndex != nextTabIndex)
            {
                for (var i = 0; i < tabButtons.Count - 1; i++)
                {
                    if (tabButtons[nextTabIndex].Interactable) break;

                    nextTabIndex = nextTabIndex > 0
                        ? nextTabIndex - 1 : wrapping 
                            ? tabButtons.Count - 1 : currentTabIndex;

                    if (nextTabIndex == currentTabIndex) return;
                }

                selectedTab.Deselect();
                selectedTab = tabButtons[nextTabIndex];
                selectedTab.Select();
            }
        }

        public void SelectTab(TabSystem.TabButton button)
        {
            if (selectedTab == button)
            {
                if (allowOFF)
                {
                    selectedTab.Deselect();
                    selectedTab = null;
                    return;
                }
                return;
            }

            if (selectedTab != null)
            {
                selectedTab.Deselect();
            }
            
            selectedTab = button;
            selectedTab.Select();
        }

        private void SelectFirstInteractableTab()
        {
            if (tabButtons.Count == 0 || selectedTab != null) return;
            
            switch (tabSelection)
            {
                case TabSelection.First:
                {
                    foreach (var tab in tabButtons)
                    {
                        SelectTabIfInteractable(tab);
                    }

                    break;
                }
                case TabSelection.Last:
                {
                    for (var tabIndex = tabButtons.Count - 1; tabIndex >= 0; tabIndex--)
                    {
                        SelectTabIfInteractable(tabButtons[tabIndex]);
                    }

                    break;
                }
                case TabSelection.None:
                {
                    DeselectAllTabs();

                    break;
                }
                default:
                {
                    throw new ArgumentOutOfRangeException();
                }
            }
        }
        
        private void SelectTabIfInteractable(TabSystem.TabButton tab)
        {
            if (selectedTab == null && tab.Interactable)
            {
                SelectTab(tab);
            }
        }

        private void DeselectAllTabs()
        {
            selectedTab = null;
            
            foreach (var tab in tabButtons)
            {
                tab.Deselect();
            }
        }

        public enum TabSelection
        {
            None,
            First,
            Last,
        }
    }
}