using UnityEngine;
using CustomObjectPool;

public class Daemon : EnemyBase
{
	private int _angerCounter = 0;
	private bool _superAnger = false;
	private int _currTurn = 0;
	private int _lastEmoTurn = 0;
	private bool _chagingEmotion = false;

	protected override void OnEnable()
	{
		base.OnEnable();
		emotionHandler.emotionStateEventChannelSO.EventChannel += ResetEmoTurn;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		emotionHandler.emotionStateEventChannelSO.EventChannel -= ResetEmoTurn;
	}

	protected override void Awake()
	{
		base.Awake();
		charStatSO.SetStat(CharStat.ATK, 1, init: true);
		charStatSO.SetStat(CharStat.DEF, 30, init: true);
		charStatSO.SetStat(CharStat.Dodge, 15, init: true);
		charStatSO.SetStat(CharStat.Crit, 30, init: true);

		//hpInforSO.maxHP = 100f;
		//hpInforSO.currentHP = 1000f;
	}

	public int AngerCounter 
	{
		get {return _angerCounter;}
		private set {;}
	}

	public bool SuperAnger
	{
		get{return _superAnger;}
		private set{;}
	}
	public override void TurnBeginSkill()
	{
		_currTurn++;
		if(_currTurn == 1)
		{
			_passiveEventChannel?.RaiseEvent("AngerCounter", true, 0);
			ChangeToRandomEmotion();
		}


		if(hpInforSO.currentHP/ hpInforSO.maxHP <= 0.3f)
		{
			emotionHandler.ChangeEmotion(EmotionState.Fear);
			_angerCounter = 0;
			_superAnger = false;

			charStatSO.SetStat(CharStat.DEF, charStatSO.GetStat(CharStat.DEF) * 1.5f);
			_passiveEventChannel?.RaiseEvent("LastStance", true, 0);
			_passiveEventChannel?.RaiseEvent("AngerCounter", true, 0);
			_passiveEventChannel?.RaiseEvent("SuperAnger", false, 0);
			_passiveEventChannel?.RaiseEvent("AngerHint", false, 0);
			_chagingEmotion = true;
		}
	}

	public override void TurnEndSkill()
	{
		_angerCounter++;
		_passiveEventChannel?.RaiseEvent("AngerCounter", true, _angerCounter);
		if(_angerCounter >= 3)
		{
			_superAnger = true;
			emotionHandler.ChangeEmotion(EmotionState.Anger);
			_passiveEventChannel?.RaiseEvent("SuperAnger", true, 0);
			_passiveEventChannel?.RaiseEvent("AngerHint", true, 0);
			_passiveEventChannel?.RaiseEvent("AngerCounter", false, 0);
		}

		if(_chagingEmotion && _currTurn - _lastEmoTurn >= 2)
		{
			ChangeToRandomEmotion();
		}
	}

	public override void BeforeHitSkill(bool isOpposed, bool isCrit, EmotionState hitState)
	{
		if(!_superAnger && isOpposed)
		{
			_angerCounter--;
			_passiveEventChannel?.RaiseEvent("AngerCounter", true, _angerCounter);
		}

		if(_superAnger && isCrit)
		{
			_superAnger = false;
			_angerCounter = 0;
			_passiveEventChannel?.RaiseEvent("SuperAnger", false, 0);
			_passiveEventChannel?.RaiseEvent("AngerHint", false, 0);
			_passiveEventChannel?.RaiseEvent("AngerCounter", true, _angerCounter);
			ChangeToRandomEmotion();
		}
	}
	public override void Attack()
	{
		float modifier = 1.0f;
		if (!canATK) return;

		if(_superAnger)
		{
			modifier = 20.0f;
		}

		canATK = false;
		// Implement the logic for enemy attack.
		animator.SetTrigger("Attack");
		OnAttackEvent?.Invoke(charStatSO.GetStat(CharStat.ATK) * modifier
				, emotionHandler.currentEmotion.GetCurrentEmotion());

		canATK = true;
	}

	public override void GetHit(float inDamage, EmotionState emotionState)
	{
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
		    EmotionManager.OnDodgeEvent(emotionHandler);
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

		if(hpInforSO.currentHP <= 0)
		{
			Death();
		}
	}


	void ResetEmoTurn(EmotionState emotionState)
	{
		_lastEmoTurn = _currTurn;
	}

	void ChangeToRandomEmotion()
	{
		if(_superAnger) return;
		_lastEmoTurn = _currTurn;

		EmotionState currEmo = emotionHandler.currentEmotion.GetCurrentEmotion();
		EmotionState randomEmo = currEmo;

		while(randomEmo == currEmo)
		{
			int rand = Random.Range(0, 2);

			switch(rand)
			{
				case 0:
					randomEmo = EmotionState.Joy;
					break;
				case 1:
					randomEmo = EmotionState.Sorrow;
					break;
				case 2:
					randomEmo = EmotionState.Fear;
					break;
				default:
					break;
			}
		}
		emotionHandler.ChangeEmotion(randomEmo);
	}
}
