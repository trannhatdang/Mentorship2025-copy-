using CustomObjectPool;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class Minotaur : EnemyBase
{
	private int _turnsInJoy = 0;
	private int _currTurn = 0;
	private int _tryndamereTurn = 0;
	private bool _startedTurnInJoy = false;
	private bool _seriousMode = false;
	protected override void Awake()
	{
		base.Awake();
		charStatSO.SetStat(CharStat.ATK, 1f * stageSlotInfoSO.scaleDam, init: true);
		charStatSO.SetStat(CharStat.DEF, 10 * stageSlotInfoSO.scaleDam, init: true);
		charStatSO.SetStat(CharStat.Dodge, 25 * stageSlotInfoSO.scaleDam, init: true);
		charStatSO.SetStat(CharStat.Crit, 30 * stageSlotInfoSO.scaleDam, init: true);
	}
	protected override void TurnBeginSkill()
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
		HandleAtkRequest();
	}

	protected override void TurnEndSkill()
	{
		if (_startedTurnInJoy && emotionHandler.currentEmotion.GetCurrentEmotion() == EmotionState.Joy)
		{
			_turnsInJoy++;
			_passiveEventChannel.RaiseEvent("CumulativeJoy", true, _turnsInJoy);
			charStatSO.SetStat(CharStat.ATK, charStatSO.GetStat(CharStat.ATK) * .1f, false);
		}
	}

	protected override void BeforeHitSkill(bool isCrit, EmotionState emotionState)
	{
		if (isCrit)
		{
			emotionHandler.ChangeEmotion(EmotionState.Neutral);
		}
	}


}
