using CustomObjectPool;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class Minotaur : EnemyBase
{
	private int _turnsInJoy = 0;
	private int _currTurn = 0;
	private bool _startedTurnInJoy = false;
	private bool _seriousMode = false;
	protected override void Awake()
	{
		base.Awake();
		charStatSO.SetStat(CharStat.ATK, 1f, init: true);
		charStatSO.SetStat(CharStat.DEF, 30, init: true);
		charStatSO.SetStat(CharStat.Dodge, 15, init: true);
		charStatSO.SetStat(CharStat.Crit, 30, init: true);
	}
	public override void TurnBeginSkill()
	{
		_currTurn++;
		if(_currTurn == 1)
		{
			emotionHandler.ChangeEmotion(EmotionState.Joy);
		}

		if(hpInforSO.currentHP / hpInforSO.maxHP <= 0.2f)
		{
			_seriousMode = true;
			charStatSO.SetStat(CharStat.ATK, charStatSO.GetStat(CharStat.ATK) * 1.4f, false);
			charStatSO.SetStat(CharStat.DEF, charStatSO.GetStat(CharStat.DEF) * 1.3f, false);
			_passiveEventChannel.RaiseEvent("SeriousNow", true);
		}

		if(!_seriousMode && Random.Range(0, 5) == 0)
		{
			emotionHandler.ChangeEmotion(EmotionState.Joy);
		}

		_passiveEventChannel.RaiseEvent("CumulativeJoy", true, _turnsInJoy);
		if(emotionHandler.currentEmotion.GetCurrentEmotion() == EmotionState.Joy)
		{
			_startedTurnInJoy = true;
		}
	}

	public override void TurnEndSkill()
	{
		if(_startedTurnInJoy && emotionHandler.currentEmotion.GetCurrentEmotion() == EmotionState.Joy)
		{
			_turnsInJoy++;
			charStatSO.SetStat(CharStat.ATK, charStatSO.GetStat(CharStat.ATK) * 1.002f, false);
		}
	}

	public override void BeforeHitSkill(bool isOpposed, bool isCrit, EmotionState emotionState)
	{
		if(isCrit) 
		{
			emotionHandler.ChangeEmotion(EmotionState.Neutral);
		}
	}
	public async override void BeginTurn()
	{
		TurnBeginSkill();

		// Use if to avoid the context that changing to anger then suddenly change to sorrow.
		// Check face anger enemy.
		if(!_seriousMode)
		{
			if (!EmotionManager.OnFaceAngerEvent(emotionHandler, playableListInforSO.enemy.GetEmotionHandler()))
			{
			    // Check hp
			    EmotionManager.OnLowHPEvent(emotionHandler, hpInforSO.currentHP, hpInforSO.maxHP);
			}
		}

		// Implement the logic for beginning the enemy's turn.
		await UniTask.Delay(2000);
		Attack();
		await UniTask.Delay(1000);
		EndTurn();
	}
	public override void GetHit(float inDamage, EmotionState emotionState)
	{
		// Implement the logic for when the enemy gets hit.
		bool isOpposed = false;
		bool isCrit = false;

		float finalDamage = OnHitEvent?.Invoke(inDamage, emotionState) ?? inDamage;
		if (finalDamage != inDamage) isOpposed = true;

		// Apply DEF to the final damage.
		finalDamage = CalDamManager.CalDamAfterDEF(charStatSO.GetStat(CharStat.DEF), finalDamage);

		// Check crit.
		if (Utils.GetPercent(charStatSO.GetStat(CharStat.Crit)))
		{
		    // Increase damage by 25%.
		    finalDamage += finalDamage * (GameConfig.CritIncDam / 100f);
		    isCrit = true;
		}

		// Check dodge.
		if (Utils.GetPercent(charStatSO.GetStat(CharStat.Dodge)))
		{
		    // Player dodged the attack.
		    if(!_seriousMode) EmotionManager.OnDodgeEvent(emotionHandler);
		    GetDodgeAnim(2, 0.15f);
		    ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
		    .GetCombatTextEffect("Dodge", transform.position);
		    return; // No damage taken.
		}

		BeforeHitSkill(isOpposed, isCrit, emotionState);

		// Apply the final damage to the player's health.
		hpInforSO.OnChangeHPEvent?.Invoke(-finalDamage);
		animator.SetTrigger("Hit");
		Vector3 offset = new Vector3(-1, 0, 0);
		ObjectPoolManager.GetPoolingObject<HitEffectManager>()?
		.GetHitEffect(transform.position + offset);

		ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
		.GetCombatTextEffect((-finalDamage).ToString(), transform.position
				, isOpposed: isOpposed, isCrit: isCrit);


		if(!_seriousMode) EmotionManager.OnHitEvent(emotionHandler);
		AfterHitSkill(emotionHandler.currentEmotion.GetCurrentEmotion());

		if (hpInforSO.currentHP <= 0)
		{
		    Death();
		}

	}
}
