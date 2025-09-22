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

	private float _damageThisTurn = 0;
	private float _defPreDespair;
	private float _maxDef;

	protected override void Awake()
	{
		base.Awake();
		charStatSO.SetStat(CharStat.ATK, 15f * stageSlotInfoSO.scaleDam, init: true);
		charStatSO.SetStat(CharStat.DEF, 15 * stageSlotInfoSO.scaleDam, init: true);
		charStatSO.SetStat(CharStat.Dodge, 20 * stageSlotInfoSO.scaleDam, init: true);
		charStatSO.SetStat(CharStat.Crit, 30 * stageSlotInfoSO.scaleDam, init: true);
		_maxDef = 18 * stageSlotInfoSO.scaleDam;
	}
    protected override void TurnBeginSkill()
    {
        _damageThisTurn = 0;
        if (charStatSO.GetStat(CharStat.DEF) >= _maxDef)
        {
            charStatSO.SetStat(CharStat.DEF, 15 * stageSlotInfoSO.scaleDam, init: true);
        }

        _currTurn++;
        if (_currTurn == 1)
        {
            emotionHandler.ChangeEmotion(EmotionState.Sorrow);
            _passiveEventChannel.RaiseEvent("SorrowCounter", true, 0);
        }

        if (hpInforSO.currentHP / hpInforSO.maxHP <= 0.35f && emotionHandler.currentEmotion.GetCurrentEmotion() != EmotionState.Sorrow)
        {
            emotionHandler.ChangeEmotion(EmotionState.Sorrow);
        }

        if (emotionHandler.currentEmotion.GetCurrentEmotion() == EmotionState.Sorrow)
        {
            _startedTurnInSorrow = true;
        }

        if (_deepInDespair)
        {
            cardEffectController.AddEffect(new StatBoost(CharStat.ATK, 3f * stageSlotInfoSO.scaleDam, BoostType.Percentage, 2));
            cardEffectController.AddEffect(new StatBoost(CharStat.DEF, 3f * stageSlotInfoSO.scaleDam, BoostType.Percentage, 2));
            Attack();
        }
        else
        {
            Attack();
        }
	}
	protected override void TurnEndSkill()
	{
		if (!_deepInDespair && _startedTurnInSorrow && emotionHandler.currentEmotion.GetCurrentEmotion() == EmotionState.Sorrow)
		{
			_turnsInSorrow++;
			_passiveEventChannel.RaiseEvent("SorrowCounter", true, _turnsInSorrow);
		}

		if (!_deepInDespair && _turnsInSorrow >= 2)
		{
			_passiveEventChannel.RaiseEvent("SorrowCounter", false, 0);
			_passiveEventChannel.RaiseEvent("DeepInDespair", true, 3);
			_deepInDespair = true;
			_turnsInDespair = 0;
			_turnsInSorrow = -1;
			_defPreDespair = charStatSO.GetStat(CharStat.DEF);
		}
		else if (_turnsInDespair >= 2)
		{
			_deepInDespair = false;
			_turnsInDespair = 0;
			_turnsInSorrow = 0;
			_passiveEventChannel.RaiseEvent("DeepInDespair", false);
			_passiveEventChannel.RaiseEvent("SorrowCounter", true, 0);
			charStatSO.SetStat(CharStat.DEF, _defPreDespair);
		}
		else if (_deepInDespair)
		{
			_turnsInDespair++;
			_passiveEventChannel.RaiseEvent("DeepInDespair", true, 3 - _turnsInDespair);
		}

		_startedTurnInSorrow = false;
	}
	protected override void BeforeHitSkill(bool isCrit, EmotionState emotionState)
	{
		if(_deepInDespair)
		{
			charStatSO.SetStat(CharStat.DEF, 2147483647);
		}
		else if(isCrit)
		{
			emotionHandler.ChangeEmotion(EmotionState.Sorrow);
		}
	}
	protected override void AfterHitSkill(float damage, EmotionState currEmotion)
	{
		_damageThisTurn += damage;

		if(_damageThisTurn >= 50)
		{
			_passiveEventChannel.RaiseEvent("all", false, 0);
			_passiveEventChannel.RaiseEvent("SorrowCounter", true, --_turnsInSorrow);
			_startedTurnInSorrow = false;
		}
	}
}
