using CustomObjectPool;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class Mushroom : EnemyBase
{
	private bool _deepInDespair = false;
	private bool _startedTurnInSorrow = false;
	private int _currTurn = 0;
	private int _turnsInSorrow = 0;
	private int _turnsInDespair = 0;
	private float _maxDef;
	[SerializeField] VoidEventChannelSO _onMissedAttack;

	protected override void Awake()
	{
		base.Awake();
		charStatSO.SetStat(CharStat.ATK, 15f * stageSlotInfoSO.scaleDam, init: true);
		charStatSO.SetStat(CharStat.DEF, 15 * stageSlotInfoSO.scaleDam, init: true);
		charStatSO.SetStat(CharStat.Dodge, 20 * stageSlotInfoSO.scaleDam, init: true);
		charStatSO.SetStat(CharStat.Crit, 30 * stageSlotInfoSO.scaleDam, init: true);
		_maxDef = 18 * stageSlotInfoSO.scaleDam;
	}
	protected override void OnEnable()
	{
		base.OnEnable();
		_onMissedAttack.EventChannel += ChangeToSorrow;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		_onMissedAttack.EventChannel -= ChangeToSorrow;
	}
	public async override void BeginTurn()
	{
		TurnBeginSkill();
		if(charStatSO.GetStat(CharStat.DEF) >= _maxDef)
		{
			charStatSO.SetStat(CharStat.DEF, 15 * stageSlotInfoSO.scaleDam, init: true);
		}


		if(!_deepInDespair)
		{
			// EmotionManager.OnFaceAngerEvent(emotionHandler, playableListInforSO.enemy.GetEmotionHandler());
		}

		// Implement the logic for beginning the enemy's turn.
		await UniTask.Delay(2000);
		Attack();
		await UniTask.Delay(1000);
		EndTurn();
	}
	public override void TurnBeginSkill()
	{
		_currTurn++;
		if(_currTurn == 1)
		{
			emotionHandler.ChangeEmotion(EmotionState.Sorrow);
			_passiveEventChannel.RaiseEvent("SorrowCounter", true, 0);
		}

		if(hpInforSO.currentHP / hpInforSO.maxHP <= 0.35f && emotionHandler.currentEmotion.GetCurrentEmotion() != EmotionState.Sorrow)
		{
			emotionHandler.ChangeEmotion(EmotionState.Sorrow);
		}

		if(emotionHandler.currentEmotion.GetCurrentEmotion() == EmotionState.Sorrow)
		{
			_startedTurnInSorrow = true;
		}
	}
	public override void TurnEndSkill()
	{
		if(!_deepInDespair && _startedTurnInSorrow && emotionHandler.currentEmotion.GetCurrentEmotion() == EmotionState.Sorrow)
		{
			_turnsInSorrow++;
			_passiveEventChannel.RaiseEvent("SorrowCounter", true, _turnsInSorrow);
		}

		if(!_deepInDespair && _turnsInSorrow >= 2)
		{
			_passiveEventChannel.RaiseEvent("DeepInDespair", true, 3);
			_passiveEventChannel.RaiseEvent("SorrowCounter", false, 0);
			_deepInDespair = true;
			_turnsInDespair = 0;
			_turnsInSorrow = -1;
		}
		else if(_turnsInDespair >= 2)
		{
			_deepInDespair = false;
			_turnsInDespair = 0;
			_turnsInSorrow = 0;
			_passiveEventChannel.RaiseEvent("DeepInDespair", false);
			_passiveEventChannel.RaiseEvent("SorrowCounter", true, 0);
		}
		else if(_deepInDespair)
		{
			_turnsInDespair++;
			_passiveEventChannel.RaiseEvent("DeepInDespair", true, 3-_turnsInDespair);
		}

		_startedTurnInSorrow = false;
	}
	public override void BeforeHitSkill(bool isOpposed, bool isCrit, EmotionState emotionState)
	{
		if(emotionState == EmotionState.Joy)
		{
			emotionHandler.ChangeEmotion(EmotionState.Joy);
			_passiveEventChannel.RaiseEvent("SorrowCounter", false, 0);
			_turnsInSorrow = 0;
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
		if (!canATK) return;

		canATK = false;
		animator.SetTrigger("Attack");
		OnAttackEvent?.Invoke(charStatSO.GetStat(CharStat.ATK)
				, emotionHandler.currentEmotion.GetCurrentEmotion());

		canATK = true;
	}
	public override void GetHit(float inDamage, EmotionState emotionState)
	{
		Vector3 combatTxtoffset = new Vector3(-1, 2, 0);
		if (_deepInDespair)
		{
			// CombatTextManager.Instance?
			ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
				.GetCombatTextEffect("Invulnerable!", transform.position + combatTxtoffset);
			return;
		}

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

		// Apply DEF to the final damage.
		finalDamage = CalDamManager.CalDamAfterDEF(charStatSO.GetStat(CharStat.DEF), finalDamage);
		
		// Check crit.
		if (Utils.GetPercent(charStatSO.GetStat(CharStat.Crit)))
		{
		    // Increase damage by 25%.
		    finalDamage += finalDamage * (GameConfig.CritIncDam / 100f);
		    isCrit = true;
		    if(emotionHandler.currentEmotion.GetCurrentEmotion() != EmotionState.Sorrow)
		    {
			    emotionHandler.ChangeEmotion(EmotionState.Sorrow);
		    }
		    if(_turnsInSorrow < 0)
		    {
			    _passiveEventChannel.RaiseEvent("SorrowCounter", true, 0);
			    _turnsInSorrow = 0;
		    }
		}

		// Check dodge.
		if (Utils.GetPercent(charStatSO.GetStat(CharStat.Dodge)))
		{
			// Player dodged the attack.
			GetDodgeAnim(2, 0.15f);
		    // CombatTextManager.Instance?
			ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
		    .GetCombatTextEffect("Dodge", transform.position + combatTxtoffset);
		    return; // No damage taken.
		}

		BeforeHitSkill(isOpposed, isCrit, emotionState);
		finalDamage = CalDamManager.PurifyFinalDam(finalDamage);
		hpInforSO.OnChangeHPEvent?.Invoke(-finalDamage);
		animator.SetTrigger("Hit");
		Vector3 hitOffset = new Vector3(-1, 0, 0);
		// HitEffectManager.Instance?
		ObjectPoolManager.GetPoolingObject<HitEffectManager>()?
		.GetHitEffect(transform.position + hitOffset);

		// CombatTextManager.Instance?
		// ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
		// .GetCombatTextEffect((-finalDamage).ToString(), transform.position + combatTxtoffset
		// 		, isOpposed: isOpposed, isCrit: isCrit);

		// if(hpInforSO.currentHP <= 0)
		// {
		// 	_ = Death();
		// }
	}

	void ChangeToSorrow()
	{
		emotionHandler.ChangeEmotion(EmotionState.Sorrow);
	}
}
