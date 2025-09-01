using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(Dialogue))]
public class DialogueDrawer : PropertyDrawer
{
    Dialogue _currentDialouge;
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
	return EditorGUIUtility.singleLineHeight * 12 + 2 * 5 + 10;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
	float spacing = 2f;

	SerializedProperty typeProp = property.FindPropertyRelative("_type");
	SerializedProperty speakerSpriteProp = property.FindPropertyRelative("_speakerSprite");
	SerializedProperty speakerNameProp = property.FindPropertyRelative("_speakerName");
	SerializedProperty speakerXPositionProp = property.FindPropertyRelative("_speakerXPosition");
	SerializedProperty textProp = property.FindPropertyRelative("_text");
	SerializedProperty delayInFramesProp = property.FindPropertyRelative("_delayInFrames");
	SerializedProperty skippableProp = property.FindPropertyRelative("_skippable");
	SerializedProperty freezesGameProp = property.FindPropertyRelative("_freezesGame");

	EditorGUI.PropertyField(new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight), typeProp);
	position.y += EditorGUIUtility.singleLineHeight + spacing;

	EditorGUI.PropertyField(new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight), speakerSpriteProp);
	position.y += EditorGUIUtility.singleLineHeight + spacing;

	EditorGUI.PropertyField(new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight), speakerNameProp);
	position.y += EditorGUIUtility.singleLineHeight + spacing;

	EditorGUI.PropertyField(new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight), speakerXPositionProp);
	position.y += EditorGUIUtility.singleLineHeight + spacing;

	EditorGUI.PropertyField(new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight * 5), textProp);
	position.y += EditorGUIUtility.singleLineHeight * 5 + spacing;

	EditorGUI.PropertyField(new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight), delayInFramesProp);
	position.y += EditorGUIUtility.singleLineHeight + spacing;

	EditorGUI.PropertyField(new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight), skippableProp);
	position.y += EditorGUIUtility.singleLineHeight + spacing;

	EditorGUI.PropertyField(new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight), freezesGameProp);
    }
}
