using System;
using UnityEngine;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
using System.Reflection;
#endif

	[AttributeUsage(AttributeTargets.Field)]
	// ReSharper disable once CheckNamespace
	public class ButtonAttribute : PropertyAttribute
	{

		public readonly string Text;
		public readonly string Method;
		public readonly bool RegisterUndo;

		public ButtonAttribute(string text, string method = null, bool registerUndo = false)
		{
			Text = text;
			Method = method;
			RegisterUndo = registerUndo;
		}
	}

#if UNITY_EDITOR
[CustomPropertyDrawer(typeof(ButtonAttribute))]
public class ButtonDrawer : PropertyDrawer
{
	private MethodInfo _method;

	private static void CheckPoint(Object target, string name)
	{
		if (Application.isPlaying || target == null)
		{
			return;
		}

		if (target)
		{
			Undo.RecordObject(target, name);
		}
		else
		{
			Debug.LogError("Undo.RecordObject Error");
		}
	}

	private static void CheckChanges(Object target)
	{
		if (Application.isPlaying || target == null)
		{
			return;
		}

		EditorUtility.SetDirty(target);
	}

	public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
	{
		return 27.0f;
	}

	public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
	{
		if (attribute is not ButtonAttribute button) return;

		if (property.propertyType == SerializedPropertyType.Boolean)
		{
			position.height = 25.0f;
			
			if (button.RegisterUndo)
			{
				CheckPoint(property.serializedObject.targetObject, string.Format("Button {0} changes", button.Text));
			}

			if (GUI.Button(position, button.Text))
			{
				if (string.IsNullOrEmpty(button.Method) == false)
				{
					if (_method == null)
					{
						_method = property.serializedObject.targetObject.GetType().GetMethod(button.Method,
							BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
					}

					_method?.Invoke(property.serializedObject.targetObject, null);
				}
			}

			if (GUI.changed)
			{
				if (button.RegisterUndo)
				{
					CheckChanges(property.serializedObject.targetObject);
				}
			}
		}
		else
		{
			EditorGUI.LabelField(position, label.text, "Use Button with bool property.");
		}
	}
}
#endif
