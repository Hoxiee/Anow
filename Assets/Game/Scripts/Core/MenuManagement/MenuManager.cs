using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif

namespace Game.Scripts.Core.MenuManagement
{
    public class MenuManager : MonoBehaviour
    {
        private static MenuManager _instance;

#if ODIN_INSPECTOR
        [FoldoutGroup("MENU"), ShowInInspector, ReadOnly] private Menu _currentMenu;
        [FoldoutGroup("MENU"), SerializeField] private Menu startingMenu;
        [FoldoutGroup("MENU"), SerializeField] private Canvas canvasUI;
        [FoldoutGroup("MENU"), SerializeField] private Menu[] menus;
        
        [FoldoutGroup("DIALOG"), SerializeField] private Dialog dialog;
#else
        [Header("MENU")]
        [SerializeField] private Menu _currentMenu;
        [SerializeField] private Menu startingMenu;
        [SerializeField] private Canvas canvasUI;
        [SerializeField] private Menu[] menus;

        [Header("DIALOG")]
        [SerializeField] private Dialog dialog;
#endif

        public static bool HasOnScene => _instance != null;
        public static bool HasLast => _instance._history.Count > 0;
        public static Menu CurrentMenu => _instance._currentMenu;
        public static IEnumerable<Menu> Menus => _instance.menus;

        private readonly List<Menu> _menuObjects = new();
        private readonly Stack<Menu> _history = new();
        private Dialog _cachedDialog;

        private void Awake()
        {
            if (_instance == false)
            {
                _instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            if (startingMenu != null)
            {
                Show(startingMenu);
            }
        }

        private void OnDestroy()
        {
            _instance = null;
        }

        private void Update()
        {
            if (_currentMenu == null) return;
            
            if (_currentMenu.gameObject.activeSelf == false)
            {
                _currentMenu = null;
            }
        }

        public static T GetMenu<T>() where T : Menu
        {
            foreach (var menu in _instance.menus)
            {
                if (menu is T tMenu)
                {
                    return tMenu;
                }
            }

            return null;
        }

        public static void Show<T>(bool remember = true) where T: Menu
        {
            foreach (var menu in _instance.menus)
            {
                if (menu is not T) continue;
                
                if (_instance._currentMenu != null)
                {
                    if (remember)
                    {
                        _instance._history.Push(_instance._currentMenu);
                    }

                    _instance._currentMenu.Hide();
                }

                ShowOrInstantiate(menu);
            }
        }

        public static void Show(Menu menu, bool remember = true)
        {
            if (_instance._currentMenu != null)
            {
                if (remember)
                {
                    _instance._history.Push(_instance._currentMenu);
                }

                _instance._currentMenu.Hide();
            }
            
            ShowOrInstantiate(menu);
        }

        public static bool Show(string menuName, bool remember = true)
        {
            if (string.IsNullOrEmpty(menuName)) return false;

            var menu = _instance.menus.ToList().Find(m => string.Equals(m.GetType().Name, menuName, 
                StringComparison.CurrentCultureIgnoreCase));

            if (menu == null) return false;

            if (_instance._currentMenu != null)
            {
                if (remember)
                {
                    _instance._history.Push(_instance._currentMenu);
                }
                
                _instance._currentMenu.Hide();
            }

            ShowOrInstantiate(menu);

            return true;
        }

        public static void ShowLast(bool closeIfNot = false)
        {
            if (HasLast)
            {
                Show(_instance._history.Pop(), false);
                return;
            }

            if (closeIfNot)
            {
                _instance._history.Clear();
                _instance._currentMenu.Hide();
            }
        }

        private static void ShowOrInstantiate(Menu menu)
        {
            if (_instance._menuObjects.Exists(obj => obj.GetType() == menu.GetType()))
            {
                _instance._currentMenu = _instance._menuObjects.First(menuObj => menuObj.GetType() == menu.GetType());
                _instance._currentMenu.Show();
            }
            else
            {
                var menuObj = Instantiate(menu, _instance.canvasUI.transform);
                _instance._menuObjects.Add(menuObj);

                _instance._currentMenu = menuObj;
                _instance._currentMenu.Show();
            }
        }
        
        #region DIALOG

        public static void ShowDialog(Dialog.DialogData data)
        {
            if (_instance._cachedDialog != null)
            {
                Destroy(_instance._cachedDialog.gameObject);
            }
            
            _instance._cachedDialog = Instantiate(_instance.dialog, _instance.canvasUI.transform);
            _instance._cachedDialog.Init(data);
            
            _instance._cachedDialog.transform.localScale = Vector3.zero;
            _instance._cachedDialog.transform.DOScale(Vector3.one, 0.2f);
        }

        public static void CloseDialog()
        {
            Destroy(_instance._cachedDialog.gameObject);
        }
        
        #endregion
    }
}