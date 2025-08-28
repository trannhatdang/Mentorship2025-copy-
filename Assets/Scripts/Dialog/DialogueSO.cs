using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName="DialogueSO", menuName="DialogueSO")]
public class DialogueSO : ScriptableObject
{
	[SerializeField] Dialogue[] _dialogue;
}
