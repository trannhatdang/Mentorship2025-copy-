using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(DialogueSO))]
public class DialogueSOCustomEditor : Editor
{
	private DialogueSO dso;
	private SerializedProperty _dialogueEntries;
	void OnEnable() 
	{

	}
	public override void OnInspectorGUI()
	{
		base.OnInspectorGUI();
	}
}
