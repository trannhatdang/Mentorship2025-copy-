using UnityEngine;
using CustomObjectPool;
using Cysharp.Threading.Tasks;

public class FlyingDemon : EnemyBase
{
	private bool _prepareFear = false;
	private bool _horrified = false;
	[SerializeField] VoidEventChannelSO _onMissedAttack;
	protected override void OnEnable()
	{
		base.OnEnable();
		emotionHandler.emotionStateEventChannelSO.EventChannel += OnEmotionChange;
		_onMissedAttack.EventChannel += OnMissedAttack;
	}
	protected override void OnDisable()
	{
		base.OnDisable();
		emotionHandler.emotionStateEventChannelSO.EventChannel -= OnEmotionChange;
		_onMissedAttack.EventChannel -= OnMissedAttack;
	}

	protected override void Awake()
	{
		base.Awake();
		charStatSO.SetStat(CharStat.ATK, 15 * stageSlotInfoSO.scaleDam, init: true);
		charStatSO.SetStat(CharStat.DEF, 20 * stageSlotInfoSO.scaleDam, init: true);
		charStatSO.SetStat(CharStat.Dodge, 15 * stageSlotInfoSO.scaleDam, init: true);
		charStatSO.SetStat(CharStat.Crit, 30 * stageSlotInfoSO.scaleDam, init: true);
	}
	public override void TurnBeginSkill()
	{
		if (_prepareFear)
		{
			emotionHandler.ChangeEmotion(EmotionState.Fear);
			_passiveEventChannel.RaiseEvent("PrepareFear", false);
			_passiveEventChannel.RaiseEvent("Horrified", true);
			_prepareFear = false;
		}
		else if (emotionHandler.currentEmotion.GetCurrentEmotion() != EmotionState.Fear && Random.Range(0, 1) == 0)
		{
			_passiveEventChannel.RaiseEvent("PrepareFear", true);
			_prepareFear = true;
		}
	}

	public override void TurnEndSkill()
	{
	}
	public override void BeforeHitSkill(bool isOpposed, bool isCrit, EmotionState hitState)
	{
		if (_prepareFear && (hitState == EmotionState.Anger || isCrit))
		{
			_prepareFear = false;
			_passiveEventChannel.RaiseEvent("PrepareFear", false);
		}
	}
	public async override void BeginTurn()
	{
		TurnBeginSkill();

		// Use if to avoid the context that changing to anger then suddenly change to sorrow.
		// Check face anger enemy.

		// Implement the logic for beginning the enemy's turn.
		await UniTask.Delay(2000);
		Attack();
		await UniTask.Delay(1000);
		EndTurn();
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
		float modifier = 1.0f;

		if (_horrified)
		{
			modifier = 2.0f;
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
		// Implement the logic for when the enemy gets hit.
		bool isOpposed = false;
		bool isCrit = false;
		Vector3 combatTxtoffset = new Vector3(-1, 1, 0);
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

		// Apply the final damage to the player's health.
		finalDamage = CalDamManager.PurifyFinalDam(finalDamage);
		hpInforSO.OnChangeHPEvent?.Invoke(-finalDamage);
		animator.SetTrigger("Hit");
		Vector3 offset = new Vector3(-1, 0, 0);
		// HitEffectManager.Instance?
		ObjectPoolManager.GetPoolingObject<HitEffectManager>()?
		.GetHitEffect(transform.position + offset);

		// CombatTextManager.Instance?
		// ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
		// .GetCombatTextEffect((-finalDamage).ToString(), transform.position + combatTxtoffset * 2
		// 				, isOpposed: isOpposed, isCrit: isCrit);


		AfterHitSkill(emotionHandler.currentEmotion.GetCurrentEmotion());

		// if (hpInforSO.currentHP <= 0)
		// {
		// 	_ = Death();
		// 	// if (stageSlotInfoSO.newStageLv == 1 && !GameConfig.IsFirstWinEnemy)
		// 	// {
		// 	// 	GameConfig.IsFirstWinEnemy = true;
		// 	// 	Debug.LogWarning("first win " + GameConfig.IsFirstWinEnemy);
		// 	// }
		// }
	}
	public override void Death()
	{
		base.Death();
		if (stageSlotInfoSO.newStageLv == 1 && !GameConfig.IsFirstWinEnemy)
		{
			GameConfig.IsFirstWinEnemy = true;
			Debug.LogWarning("first win " + GameConfig.IsFirstWinEnemy);
		}
	}
	void OnEmotionChange(EmotionState emotionState)
	{
		if (emotionState == EmotionState.Fear)
		{
			_horrified = true;
			_passiveEventChannel.RaiseEvent("Horrified", true);
			_passiveEventChannel.RaiseEvent("PrepareFear", false);
		}
	}

	void OnMissedAttack()
	{
		if (_horrified)
		{
			_horrified = false;
			emotionHandler.ChangeEmotion(EmotionState.Neutral);
			_passiveEventChannel.RaiseEvent("Horrified", false);
		}
	}
}
