
using UnityEngine;

public class Minotaur : EnemyBase
{
	public override void TurnBeginSkill()
	{
		float percent = hpInforSO.currentHP / hpInforSO.maxHP;
		if(percent <= 0.8 && percent >= 0.2f)
		{
			emotionHandler.ChangeEmotion(EmotionState.Joy);
		}
		
		if(percent <= 0.2f)
		{
			emotionHandler.ChangeEmotion(EmotionState.Neutral);
		}
	}

	public override void TurnEndSkill()
	{
	}
}
