
using UnityEngine;

public class FlyingDemon : EnemyBase
{
	public override void TurnBeginSkill()
	{
		float percent = hpInforSO.currentHP / hpInforSO.maxHP;
		if(percent <= 1 && percent >= 0.2f)
		{
			emotionHandler.ChangeEmotion(EmotionState.Fear);
		}
		
		if(percent <= 0.2f)
		{
			emotionHandler.ChangeEmotion(EmotionState.Joy);
		}
	}

	public override void TurnEndSkill()
	{
	}
}
