using CustomObjectPool;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class Mushroom : EnemyBase
{
	private bool _lastTurnSorrow = false;
	private bool _deepInDespair = false;
	private bool _startedTurnInSorrow = false;
	private int _currTurn = 0;
	private int _turnsInSorrow = 0;
	private int _turnsInDespair = 0;
	[SerializeField] VoidEventChannelSO _onMissedAttack;
	protected override void Awake()
	{
		base.Awake();
		charStatSO.SetStat(CharStat.ATK, .5f, init: true);
		charStatSO.SetStat(CharStat.DEF, 30, init: true);
		charStatSO.SetStat(CharStat.Dodge, 1, init: true);
		charStatSO.SetStat(CharStat.Crit, 30, init: true);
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
	public override void TurnBeginSkill()
	{
		_currTurn++;
		if(_currTurn == 1)
		{
			emotionHandler.ChangeEmotion(EmotionState.Sorrow);
			_passiveEventChannel.RaiseEvent("SorrowCounter", true, 0);
		}

		if(hpInforSO.currentHP / hpInforSO.maxHP <= 0.35f)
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
			if(_lastTurnSorrow)
			{
				_turnsInSorrow++;
			}
			else
			{
				_turnsInSorrow = 1;
			}
			_passiveEventChannel.RaiseEvent("SorrowCounter", true, _turnsInSorrow);
			_lastTurnSorrow = true;
		}

		if(!_deepInDespair && _turnsInSorrow == 2)
		{
			_passiveEventChannel.RaiseEvent("DeepInDespair", true, 0);
			_passiveEventChannel.RaiseEvent("SorrowCounter", false, 0);
			_deepInDespair = true;
			_turnsInDespair = 0;
		}
		else if(_turnsInDespair >= 5)
		{
			_deepInDespair = false;
			_turnsInDespair = 0;
			_passiveEventChannel.RaiseEvent("DeepInDespair", false);
			_passiveEventChannel.RaiseEvent("SorrowCounter", true, 0);
		}
		else if(_deepInDespair)
		{
			_turnsInDespair++;
			_passiveEventChannel.RaiseEvent("DeepInDespair", true, _turnsInDespair);
		}

		_startedTurnInSorrow = false;
	}
	public override void BeforeHitSkill(bool isOpposed, bool isCrit, EmotionState emotionState)
	{
		if(emotionState == EmotionState.Joy && !isCrit)
		{
			emotionHandler.ChangeEmotion(EmotionState.Joy);
			_passiveEventChannel.RaiseEvent("SorrowCounter", false, 0);
			_turnsInSorrow = 0;
		}
	}
	public async override void BeginTurn()
	{
		TurnBeginSkill();

		if(!_deepInDespair)
		{
			EmotionManager.OnFaceAngerEvent(emotionHandler, playableListInforSO.enemy.GetEmotionHandler());
		}

		// Implement the logic for beginning the enemy's turn.
		await UniTask.Delay(2000);
		Attack();
		await UniTask.Delay(1000);
		EndTurn();
	}
	public override void Attack()
	{
		if (!canATK) return;

		canATK = false;
		// Implement the logic for enemy attack.
		animator.SetTrigger("Attack");
		OnAttackEvent?.Invoke(charStatSO.GetStat(CharStat.ATK)
				, emotionHandler.currentEmotion.GetCurrentEmotion());

		canATK = true;
	}
	public override void GetHit(float inDamage, EmotionState emotionState)
	{
		if(_deepInDespair)
		{
		    ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
			    .GetCombatTextEffect("Invulnerable!", transform.position);
		    return;
		}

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
		    emotionHandler.ChangeEmotion(EmotionState.Sorrow);
		    _passiveEventChannel.RaiseEvent("SorrowCounter", false, 0);
		}

		// Check dodge.
		if (Utils.GetPercent(charStatSO.GetStat(CharStat.Dodge)))
		{
		    // Player dodged the attack.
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

	void ChangeToSorrow()
	{
		emotionHandler.ChangeEmotion(EmotionState.Sorrow);
	}
}
