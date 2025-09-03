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
		charStatSO.SetStat(CharStat.ATK, 15f * stageSlotInfoSO.scaleDam, init: true);
		charStatSO.SetStat(CharStat.DEF, 10 * stageSlotInfoSO.scaleDam, init: true);
		charStatSO.SetStat(CharStat.Dodge, 25 * stageSlotInfoSO.scaleDam, init: true);
		charStatSO.SetStat(CharStat.Crit, 30 * stageSlotInfoSO.scaleDam, init: true);
	}
	public override void TurnBeginSkill()
	{
		_currTurn++;
		if (_currTurn == 1)
		{
			emotionHandler.ChangeEmotion(EmotionState.Joy);
		}

		if (hpInforSO.currentHP / hpInforSO.maxHP <= 0.2f)
		{
			_seriousMode = true;
			charStatSO.SetStat(CharStat.ATK, charStatSO.GetStat(CharStat.ATK) * 0.4f, false);
			charStatSO.SetStat(CharStat.DEF, charStatSO.GetStat(CharStat.DEF) * 0.3f, false);
			_passiveEventChannel.RaiseEvent("SeriousNow", true);
		}

		if (!_seriousMode && Random.Range(0, 2) == 0)
		{
			emotionHandler.ChangeEmotion(EmotionState.Joy);
		}

		_passiveEventChannel.RaiseEvent("CumulativeJoy", true, _turnsInJoy);
		if (emotionHandler.currentEmotion.GetCurrentEmotion() == EmotionState.Joy)
		{
			_startedTurnInJoy = true;
		}
	}

	public override void TurnEndSkill()
	{
		if (_startedTurnInJoy && emotionHandler.currentEmotion.GetCurrentEmotion() == EmotionState.Joy)
		{
			_turnsInJoy++;
			_passiveEventChannel.RaiseEvent("CumulativeJoy", true, _turnsInJoy);
			charStatSO.SetStat(CharStat.ATK, charStatSO.GetStat(CharStat.ATK) * 0.1f, false);
		}
	}

	public override void BeforeHitSkill(bool isOpposed, bool isCrit, EmotionState emotionState)
	{
		if (isCrit)
		{
			emotionHandler.ChangeEmotion(EmotionState.Neutral);
		}
	}
	public async override void BeginTurn()
	{
		TurnBeginSkill();

		if (!_seriousMode)
		{
			// if (!EmotionManager.OnFaceAngerEvent(emotionHandler, playableListInforSO.enemy.GetEmotionHandler()))
			// {
			// 	EmotionManager.OnLowHPEvent(emotionHandler, hpInforSO.currentHP, hpInforSO.maxHP);
			// }
		}

		await UniTask.Delay(2000);
		Attack();
		await UniTask.Delay(1000);
		EndTurn();
	}
	public override void GetHit(float inDamage, EmotionState emotionState)
	{
		Vector3 combatTxtoffset = new Vector3(-1, 1, 0);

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
			if (!_seriousMode)
			{
				// EmotionManager.OnDodgeEvent(emotionHandler);
			}
			GetDodgeAnim(2, 0.15f);
			// CombatTextManager.Instance?
			ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
			.GetCombatTextEffect("Dodge", transform.position + combatTxtoffset);
			return;
		}

		BeforeHitSkill(isOpposed, isCrit, emotionState);
		finalDamage = CalDamManager.PurifyFinalDam(finalDamage);
		hpInforSO.OnChangeHPEvent?.Invoke(-finalDamage);
		animator.SetTrigger("Hit");
		Vector3 offset = new Vector3(-1, 0, 0);
		// HitEffectManager.Instance?
		ObjectPoolManager.GetPoolingObject<HitEffectManager>()?
		.GetHitEffect(transform.position + offset);

		// CombatTextManager.Instance?
		// ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
		// .GetCombatTextEffect((-finalDamage).ToString(), transform.position + combatTxtoffset
		// 		, isOpposed: isOpposed, isCrit: isCrit);


		if (!_seriousMode)
		{
			// EmotionManager.OnHitEvent(emotionHandler);
		}
		AfterHitSkill(emotionHandler.currentEmotion.GetCurrentEmotion());

		// if (hpInforSO.currentHP <= 0)
		// {
		// 	_ = Death();
		// }
	}
}
