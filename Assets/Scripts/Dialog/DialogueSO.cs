using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName="DialogueSO", menuName="DialogueSO")]
public class DialogueSO : ScriptableObject
{
	public List<Dialogue> DialogueEntries 
	{
		get => _dialogueEntries;
		private set {;}
	}
	public bool IsDone = false;
	[SerializeField] List<Dialogue> _dialogueEntries;
}
