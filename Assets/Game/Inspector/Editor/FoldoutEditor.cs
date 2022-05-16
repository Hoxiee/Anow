using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using EasyButtons.Editor;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

[CustomEditor(typeof(Object), true, isFallback = true)]
[CanEditMultipleObjects]
public class FoldoutEditor : Editor
{
    #region Members
    private readonly Dictionary<string, CacheFoldProp> _cacheFolds = new();
    private readonly List<SerializedProperty> _props = new();
    private readonly List<MethodInfo> _methods = new();
    private bool _initialized;
    #endregion
    
    private ButtonsDrawer _buttonsDrawer;

    private void OnEnable()
    {
        _initialized = false;
        _buttonsDrawer = new ButtonsDrawer(target);
    }

    private void OnDisable()
    {
        if (target != null)
        {
            foreach (var (_, value) in _cacheFolds)
            {
                if (value.Props == null || value.Props.Count == 0) continue;
                    
                EditorPrefs.SetBool(string.Format($"{value.Atr.Name}{value.Props[0].name}{target.GetInstanceID()}"), value.Expanded);
                value.Dispose();
            }
        }
    }

    public override bool RequiresConstantRepaint()
    {
        return EditorFramework.NeedToRepaint;
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        Setup();

        if (_props.Count == 0)
        {
            DrawDefaultInspector();
            return;
        }

        Body();

        serializedObject.ApplyModifiedProperties();

        void Body()
        {
            for (var i = 1; i < _props.Count; i++)
            {
                EditorGUILayout.PropertyField(_props[i], true);
            }

            if (_methods == null) return;
            foreach (var memberInfo in _methods)
            {
                this.UseButton(memberInfo);
            }

            foreach (var (_, value) in _cacheFolds)
            {
                this.UseVerticalLayout(() => Foldout(value), StyleFramework.Box, value.Atr.Styled);
                EditorGUI.indentLevel = 0;
            }
        }

        void Foldout(CacheFoldProp cache)
        {
            cache.Expanded = 
                EditorGUILayout.Foldout(cache.Expanded, cache.Atr.Name, true, StyleFramework.Foldout);

            if (cache.Expanded)
            {
                EditorGUI.indentLevel = cache.Atr.Styled ? 1 : 0;

                for (var i = 0; i < cache.Props.Count; i++)
                {
                    this.UseVerticalLayout(() => Child(i), StyleFramework.BoxChild, cache.Atr.Styled);
                }
            }

            void Child(int i)
            {
                EditorGUI.BeginDisabledGroup(cache.Atr.ReadOnly);
                EditorGUILayout.PropertyField(
                    cache.Props[i], 
                    new GUIContent(ObjectNames.NicifyVariableName(cache.Props[i].name)), 
                    true);
                EditorGUI.EndDisabledGroup();
            }
        }

        void Setup()
        {
            EditorFramework.CurrentEvent = Event.current;
            if (!_initialized)
            {
                FoldoutAttribute prevFold = default;

                var length = EditorTypes.Get(target, out var objectFields);

                for (var i = 0; i < length; i++)
                {
                    #region FOLDERS

                    var fold = Attribute.GetCustomAttribute(objectFields[i], typeof(FoldoutAttribute)) as FoldoutAttribute;
                    CacheFoldProp c;
                    if (fold == null)
                    {
                        if (prevFold != null && prevFold.FoldEverything)
                        {
                            if (!_cacheFolds.TryGetValue(prevFold.Name, out c))
                            {
                                _cacheFolds.Add(prevFold.Name, new CacheFoldProp
                                {
                                    Atr = prevFold, Types = new HashSet<string>
                                    {
                                        objectFields[i].Name
                                    }
                                });
                            }
                            else
                            {
                                c.Types.Add(objectFields[i].Name);
                            }
                        }

                        continue;
                    }

                    prevFold = fold;

                    if (!_cacheFolds.TryGetValue(fold.Name, out c))
                    {
                        var expanded = EditorPrefs.GetBool(
                            string.Format($"{fold.Name}{objectFields[i].Name}{target.GetInstanceID()}"),
                            false);

                        _cacheFolds.Add(fold.Name, new CacheFoldProp
                        {
                            Atr = fold,
                            Types = new HashSet<string>
                            {
                                objectFields[i].Name
                            },
                            Expanded = expanded
                        });
                    }
                    else c.Types.Add(objectFields[i].Name);

                    #endregion
                }

                var property = serializedObject.GetIterator();
                var next = property.NextVisible(true);
                if (next)
                {
                    do
                    {
                        HandleFoldProp(property);
                    } while (property.NextVisible(false));
                }

                _initialized = true;
            }
        }
        
        _buttonsDrawer.DrawButtons(targets);
    }

    public void HandleFoldProp(SerializedProperty prop)
    {
        var shouldBeFolded = false;

        foreach (var (_, value) in _cacheFolds)
        {
            if (value.Types.Contains(prop.name))
            {
                var pr = prop.Copy();
                shouldBeFolded = true;
                value.Props.Add(pr);

                break;
            }
        }

        if (shouldBeFolded == false)
        {
            var pr = prop.Copy();
            _props.Add(pr);
        }
    }
    
    private class CacheFoldProp
    {
        public HashSet<string> Types = new();
        public readonly List<SerializedProperty> Props = new();
        public FoldoutAttribute Atr;
        public bool Expanded;

        public void Dispose()
        {
            Props.Clear();
            Types.Clear();
            Atr = null;
        }
    }
}

public static class EditorUIHelper
{
    public static void UseVerticalLayout(this Editor e, Action action, GUIStyle style, bool styled)
    {
        if (styled)
        {
            EditorGUILayout.BeginVertical(style);
        }
        else
        {
            EditorGUILayout.BeginVertical();
        }
        
        action();
        EditorGUILayout.EndVertical();
    }

    public static void UseButton(this Editor e, MethodInfo m)
    {
        if (GUILayout.Button(m.Name))
        {
            m.Invoke(e.target, null);
        }
    }
}

public static class StyleFramework
{
    public static GUIStyle Box;
    public static GUIStyle BoxChild;
    public static GUIStyle Foldout;
    public static GUIStyle Button;
    public static GUIStyle Text;

    static StyleFramework()
    {
        var pro = EditorGUIUtility.isProSkin;

        var uiTexIn = Resources.Load<Texture2D>("foldout_arrow_closed");
        var uiTexInON = Resources.Load<Texture2D>("foldout_arrow_open");

        var cON = pro ? Color.white : new Color(51 / 255f, 102 / 255f, 204 / 255f, 1);

        Button = new GUIStyle(EditorStyles.miniButton)
        {
            font = Font.CreateDynamicFontFromOSFont(new[] {"Terminus (TTF) for Windows", "Calibri"}, 17)
        };

        Text = new GUIStyle(EditorStyles.label)
        {
            richText = true,
            contentOffset = new Vector2(0, 5),
            font = Font.CreateDynamicFontFromOSFont(new[] {"Terminus (TTF) for Windows", "Calibri"}, 14)
        };

        Foldout = new GUIStyle(EditorStyles.foldout)
        {
            overflow = new RectOffset(-10, 0, 3, 0),
            padding = new RectOffset(15, 0, 0, 0),
            active = {textColor = cON, background = uiTexIn},
            onActive = {textColor = cON, background = uiTexInON},
            focused = {textColor = cON, background = uiTexIn},
            onFocused = {textColor = cON, background = uiTexInON},
            hover = {textColor = cON, background = uiTexIn},
            onHover = {textColor = cON, background = uiTexInON}
        };

        Box = new GUIStyle(GUI.skin.box)
        {
            padding = new RectOffset(20, 0, 5, 5)
        };

        BoxChild = new GUIStyle(GUI.skin.box)
        {
            active = {textColor = cON, background = uiTexIn},
            onActive = {textColor = cON, background = uiTexInON},
            focused = {textColor = cON, background = uiTexIn},
            onFocused = {textColor = cON, background = uiTexInON}
        };
        
        EditorStyles.foldout.active.textColor = cON;
        EditorStyles.foldout.active.background = uiTexIn;
        EditorStyles.foldout.onActive.textColor = cON;
        EditorStyles.foldout.onActive.background = uiTexInON;

        EditorStyles.foldout.focused.textColor = cON;
        EditorStyles.foldout.focused.background = uiTexIn;
        EditorStyles.foldout.onFocused.textColor = cON;
        EditorStyles.foldout.onFocused.background = uiTexInON;

        EditorStyles.foldout.hover.textColor = cON;
        EditorStyles.foldout.hover.background = uiTexIn;

        EditorStyles.foldout.onHover.textColor = cON;
        EditorStyles.foldout.onHover.background = uiTexInON;
    }

    public static string FirstLetterToUpperCase(this string s)
    {
        if (string.IsNullOrEmpty(s))
        {
            return string.Empty;
        }

        var a = s.ToCharArray();
        a[0] = char.ToUpper(a[0]);
        return new string(a);
    }

    public static IList<Type> GetTypeTree(this Type t)
    {
        var types = new List<Type>();
        while (t.BaseType != null)
        {
            types.Add(t);
            t = t.BaseType;
        }

        return types;
    }
}

public static class EditorTypes
{
    public static Dictionary<int, List<FieldInfo>> Fields = new(FastComparable.Default);

    public static int Get(Object target, out List<FieldInfo> objectFields)
    {
        var t = target.GetType();

        const BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        objectFields = GetMembersInclPrivateBase(t, bindingFlags).ToList();

        return objectFields.Count;
    }

    public static IEnumerable<FieldInfo> GetMembersInclPrivateBase(Type t, BindingFlags flags)
    {
        var memberList = new List<FieldInfo>();
        memberList.AddRange(t.GetFields(flags));
        
        var currentType = t;
        while ((currentType = currentType.BaseType) != null)
        {
            memberList.AddRange(currentType.GetFields(flags));
        }
        
        return memberList.ToArray();
    }
}

public class FastComparable : IEqualityComparer<int>
{
    public static readonly FastComparable Default = new();

    public bool Equals(int x, int y)
    {
        return x == y;
    }

    public int GetHashCode(int obj)
    {
        return obj.GetHashCode();
    }
}

[InitializeOnLoad]
public static class EditorFramework
{
    internal static bool NeedToRepaint;

    internal static Event CurrentEvent;
    internal static float T;

    static EditorFramework()
    {
        EditorApplication.update += Updating;
    }

    static void Updating()
    {
        CheckMouse();

        if (NeedToRepaint)
        {
            T += Time.deltaTime;

            if (T >= 0.3f)
            {
                T -= 0.3f;
                NeedToRepaint = false;
            }
        }
    }

    private static void CheckMouse()
    {
        var ev = CurrentEvent;
        if (ev == null) return;

        if (ev.type == EventType.MouseMove)
        {
            NeedToRepaint = true;
        }
    }
}