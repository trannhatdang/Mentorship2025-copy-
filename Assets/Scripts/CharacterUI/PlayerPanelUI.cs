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

	[Header("Special Emotion Image")]
	[SerializeField] private Sprite _EuphoriaSprite;
	[SerializeField] private Sprite _RageSprite;
	[SerializeField] private Sprite _DespairSprite;
	[SerializeField] private Sprite _ParanoiaSprite;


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
			EmotionState.Euphoria => _EuphoriaSprite, // Use joy sprite for euphoria
			EmotionState.Despair => _DespairSprite, // Use sorrow sprite for despair
			EmotionState.Rage => _RageSprite, // Use anger sprite for rage
			EmotionState.Paranoia => _ParanoiaSprite, // Use fear sprite for paranoia
			_ => _neutralSprite // Default to neutral if no match
		};
	}
}
