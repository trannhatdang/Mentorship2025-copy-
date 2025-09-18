using UnityEngine;
using System;
using CustomObjectPool;
public class PlayerTutorial : Player
{
	protected override void OnEnable()
	{
		base.OnEnable();
		_statBoostEventChannel.EventChannel += OnStatBoost;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		_statBoostEventChannel.EventChannel -= OnStatBoost;
	}

	private void OnStatBoost(StatBoost statBoost)
	{
		cardEffectController.AddEffect(statBoost);
	}
	public override void HandleAtkRequest()
	{
		base.HandleAtkRequest();
	}
	public override void GetHit(float inDamage, EmotionState emotionState)
	{
		float finalDamage = inDamage;
		if (emotionHandler.currentEmotion is SorrowEmotion)
		{
			finalDamage = (emotionHandler.currentEmotion as SorrowEmotion).ShareInDam(inDamage);
		}

		if (emotionHandler.currentEmotion.GetCurrentEmotion() == EmotionState.Despair)
		{
			(emotionHandler.currentEmotion as DespairEmotion).ApplyBloodLossWhenGetHit();
		}

		hpInforSO.isCrit = false;

		// Used to modify combat text pos.
		Vector3 offset = new Vector3(0.5f, 1f, 0);

		// float finalDamage = OnHitEvent?.Invoke(inDamage, emotionState) ?? inDamage;
		// if (finalDamage != inDamage) isOpposed = true;

		// Apply DEF to the final damage.
		finalDamage = CalDamManager.CalDamAfterDEF(charStatSO.GetStat(CharStat.DEF), finalDamage);

		// Check crit.
		if (Utils.GetPercent(charStatSO.GetStat(CharStat.Crit)))
		{
			// Increase damage by 25%.
			finalDamage += finalDamage * (GameConfig.CritIncDam / 100f);
			hpInforSO.isCrit = true;
		}

		// Check dodge.
		if (Utils.GetPercent(charStatSO.GetStat(CharStat.Dodge)))
		{
			// Player dodged the attack.
			// EmotionManager.OnDodgeEvent(emotionHandler);

			// Dodge animation.
			GetDodgeAnim(-2, 0.15f);

			PlaySFX(_dodgeSFX);

			// CombatText effect.
			ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
			.GetCombatTextEffect("Dodge", transform.position + offset * 3);

			_onDodge?.RaiseEvent();
			// Set latest damage taken to 0
			_playerDataLog[PlayerDataLog.DamageTakenLastRound] = 0;
			return; // No damage taken.
		}
		// Set the latest damage taken
		_playerDataLog[PlayerDataLog.DamageTakenLastRound] = finalDamage;

		// Hit animation.
		animator.SetTrigger(_getHitAnimTrigger);

		// Get hit effect.
		// HitEffectManager.Instance?
		ObjectPoolManager.GetPoolingObject<HitEffectManager>()?
		.GetHitEffect(transform.position + offset, isPlayer: true);

		// Apply the final damage to the player's health.
		finalDamage = CalDamManager.PurifyFinalDam(finalDamage);
		hpInforSO.OnChangeHPEvent?.Invoke(-finalDamage);

		// EmotionManager.OnHitEvent(emotionHandler);

		// Play hit sfx
		PlaySFX(_hitSFX);
	}

	public override void EndTurn()
	{
		base.EndTurn();
		// heal full fp each turn in tutorial
		/*
		fPInforSO.OnChangeFPEvent(fPInforSO.maxFP);
		fPInforSO.OnEndChangeFPEvent?.Invoke();

		// heal full hp each turn in tutorial
		hpInforSO.OnChangeHPEvent(hpInforSO.maxHP);
		hpInforSO.OnEndChangeHPEvent?.Invoke();*/
	}

	public EmotionPointSO GetEmotionPointSO()
	{
		return _emotionPointSO;
	}
}
