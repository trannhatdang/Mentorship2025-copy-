
using UnityEngine;

public class Mushroom : EnemyBase
{
	public override void TurnBeginSkill()
	{
		float percent = hpInforSO.currentHP / hpInforSO.maxHP;
		if(percent <= 0.8f && percent >= 0.2f)
		{
			emotionHandler.ChangeEmotion(EmotionState.Sorrow);
		}
		
		if(percent <= 0.2f)
		{
			emotionHandler.ChangeEmotion(EmotionState.Anger);
		}
	}

	public override void TurnEndSkill()
	{
	}
}
