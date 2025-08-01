using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Characteristic", menuName = "Characteristic")]
public class CharacteristicSO : ScriptableObject
{
	public List<float> Chances;
	public List<EmotionState> Emotions;
}
