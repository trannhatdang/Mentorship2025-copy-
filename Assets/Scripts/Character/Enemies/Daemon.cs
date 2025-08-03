using UnityEngine;

public class Daemon : EnemyBase
{
	public override void TurnBeginSkill()
	{
		float percent = hpInforSO.currentHP / hpInforSO.maxHP;
		if(percent <= 0.8f && percent >= 0.2f)
		{
			emotionHandler.ChangeEmotion(EmotionState.Anger);
		}
		
		if(percent <= 0.2f)
		{
			emotionHandler.ChangeEmotion(EmotionState.Fear);
		}
	}

	public override void TurnEndSkill()
	{
	}
}
