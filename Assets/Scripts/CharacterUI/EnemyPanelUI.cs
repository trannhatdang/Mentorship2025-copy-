using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class EnemyPanelUI : CharPanelUI
{
	// [SerializeField] TMP_Text _emotion;
	// [SerializeField] EmotionState _currEmotion = EmotionState.Neutral;

	// void Start()
	// {
	// 	StartCoroutine(WiggleRoutine());
	// }

	// void Update()
	// {
	// 	switch(_currEmotion)
	// 	{
	// 		case EmotionState.Neutral:
	// 			_emotion.text = "Neutral";
	// 			break;
	// 		case EmotionState.Anger:
	// 			_emotion.text = "Anger";
	// 			break;
	// 		case EmotionState.Fear:
	// 			_emotion.text = "Fear";
	// 			break;
	// 		case EmotionState.Joy:
	// 			_emotion.text = "Joy";
	// 			break;
	// 		case EmotionState.Sorrow:
	// 			_emotion.text = "Sorrow";
	// 			break;
	// 	}
	// }

	// IEnumerator WiggleRoutine()
	// {
	//     Vector3 pos = this.gameObject.transform.position;
	//     pos.y += 1f;
	//     Vector3 startPos = this.gameObject.transform.position;
	//     bool _val = true;

	//     while (true)
	//     {
	// 	this.gameObject.transform.DOMove(((_val) ? pos : startPos), 1f);
	// 	yield return new WaitForSeconds(1f);
	// 	_val = !_val;
	//     }
	// }
}
