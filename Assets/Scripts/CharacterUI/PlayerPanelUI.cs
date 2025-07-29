using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerPanelUI : MonoBehaviour
{
	[SerializeField] TMP_Text _emotion;
	[SerializeField] EmotionState _currEmotion = EmotionState.Neutral;

	void Start()
	{

	}

	void Update()
	{
		switch(_currEmotion)
		{
			case EmotionState.Neutral:
				_emotion.text = "Neutral";
				break;
			case EmotionState.Anger:
				_emotion.text = "Anger";
				break;
			case EmotionState.Fear:
				_emotion.text = "Fear";
				break;
			case EmotionState.Joy:
				_emotion.text = "Joy";
				break;
			case EmotionState.Sorrow:
				_emotion.text = "Sorrow";
				break;
		}
	}
}
