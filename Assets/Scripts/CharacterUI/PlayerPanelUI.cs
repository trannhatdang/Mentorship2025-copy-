using UnityEngine;
using UnityEngine.UI;


public class PlayerPanelUI : CharPanelUI
{
	[Header("Emotion Image")]
	[SerializeField] private Sprite _neutralSprite;
	[SerializeField] private Sprite _angerSprite;
	[SerializeField] private Sprite _fearSprite;
	[SerializeField] private Sprite _joySprite;
	[SerializeField] private Sprite _sorrowSprite;

	[Header("Current Emotion Image")]
	[SerializeField] private Image _emotionImage;
	protected override void DisplayEmotion(EmotionState emotionState)
	{
		base.DisplayEmotion(emotionState);
		SetEmotionImage(emotionState);

	}
	private void SetEmotionImage(EmotionState emotionState)
	{
		_emotionImage.sprite = emotionState switch
		{
			EmotionState.Neutral => _neutralSprite,
			EmotionState.Anger => _angerSprite,
			EmotionState.Fear => _fearSprite,
			EmotionState.Joy => _joySprite,
			EmotionState.Sorrow => _sorrowSprite,
			_ => _neutralSprite // Default to neutral if no match
		};
	}
}
