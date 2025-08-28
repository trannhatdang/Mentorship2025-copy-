using System;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEditor;
using UnityEditorInternal;
using UnityEditor.UIElements;

/*[CustomEditor(typeof(DialogueSO))]
public class DialogueSOEditor : Editor
{
	SerializedProperty _dialogue;
	ReorderableList list;

	private void OnEnable()
	{
		_dialogue = serializedObject.FindProperty("_dialogue");

		list = new ReorderableList(serializedObject, _dialogue, true, true, true, true);

		list.drawElementCallback = DrawListItems;
		list.drawHeaderCallback = DrawHeader;
	}

	void DrawListItems(Rect rect, int index, bool isActive, bool isFocused)
	{
		SerializedProperty element = list.serializedProperty.GetArrayElementAtIndex(index);

		EditorGUI.LabelField(new Rect(rect.x, rect.y, 100, EditorGUIUtility.singleLineHeight), "Text");
		EditorGUI.PropertyField(
			new Rect(rect.x + 35, rect.y, 1000, EditorGUIUtility.singleLineHeight * 1.5f),
			element.FindPropertyRelative("_text"),
			GUIContent.none
			);
	}

	void DrawHeader(Rect rect)
	{
		string name = "Dialogue";
		EditorGUI.LabelField(rect, name);
	}

	public override void OnInspectorGUI()
	{
		serializedObject.Update();
		list.DoLayoutList();
		serializedObject.ApplyModifiedProperties();
	}
}*/

[CustomPropertyDrawer(typeof(Dialogue))]
