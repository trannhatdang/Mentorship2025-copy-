using UnityEngine;
using CustomObjectPool;
using Cysharp.Threading.Tasks;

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
		charStatSO.SetStat(CharStat.ATK, 20 * stageSlotInfoSO.scaleDam, init: true);
		charStatSO.SetStat(CharStat.DEF, 20 * stageSlotInfoSO.scaleDam, init: true);
		charStatSO.SetStat(CharStat.Dodge, 15 * stageSlotInfoSO.scaleDam, init: true);
		charStatSO.SetStat(CharStat.Crit, 30 * stageSlotInfoSO.scaleDam, init: true);
	}
	public async override void BeginTurn()
	{
		TurnBeginSkill();

		if(!_superAnger)
		{
			// EmotionManager.OnFaceAngerEvent(emotionHandler, playableListInforSO.enemy.GetEmotionHandler());
		}

		await UniTask.Delay(2000);
		Attack();
		await UniTask.Delay(1000);
		EndTurn();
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

			charStatSO.SetStat(CharStat.ATK, charStatSO.GetStat(CharStat.ATK) * 1.5f);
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
	public override void HandleAtkRequest()
	{
		if (cardEffectController.CheckStun())
		{
			Debug.Log("EnemyBase: Stunned, skipping attack.");
			canATK = false;
		}
		else
		{
			canATK = true;
		}
		float modifier = 1.0f;
		if (!canATK) return;

		if(_superAnger)
		{
			modifier = 2.5f;
		}

		canATK = false;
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
		// if (finalDamage != inDamage) 
		// {
		// 	isOpposed = true;
		// }
		// else
		// {
		// 	finalDamage = 0.1f * finalDamage;
		// }

		finalDamage = CalDamManager.CalDamAfterDEF(charStatSO.GetStat(CharStat.DEF), finalDamage);
		
		if (Utils.GetPercent(charStatSO.GetStat(CharStat.Crit)))
		{
		    finalDamage += finalDamage * (GameConfig.CritIncDam / 100f);
		    isCrit = true;
		}

		if (Utils.GetPercent(charStatSO.GetStat(CharStat.Dodge)))
		{
		    // EmotionManager.OnDodgeEvent(emotionHandler);
			GetDodgeAnim(2, 0.15f);
		    // CombatTextManager.Instance?
			ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
		    .GetCombatTextEffect("Dodge", transform.position);
		    return; 
		}

		BeforeHitSkill(isOpposed, isCrit, emotionState);
		finalDamage = CalDamManager.PurifyFinalDam(finalDamage);
		hpInforSO.OnChangeHPEvent?.Invoke(-finalDamage);
		animator.SetTrigger("Hit");
		Vector3 hitOffset = new Vector3(-1, 0, 0);
		// HitEffectManager.Instance?
		ObjectPoolManager.GetPoolingObject<HitEffectManager>()?
		.GetHitEffect(transform.position + hitOffset);

		// Vector3 combatTxtOffset = new Vector3(0f, 1f, 0f);
		// ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
		// .GetCombatTextEffect((-finalDamage).ToString(), transform.position + combatTxtOffset * 2
		// 		, isOpposed: isOpposed, isCrit: isCrit);

		// if(hpInforSO.currentHP <= 0)
		// {
		// 	_ = Death();
		// }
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
