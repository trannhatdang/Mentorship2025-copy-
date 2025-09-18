using UnityEngine;
public class FlyingDemon : EnemyBase
{
    private bool _prepareFear = false;
    private bool _horrified = false;
    private float _modifier = 10f;

    protected override void Awake()
    {
        base.Awake();
        charStatSO.SetStat(CharStat.ATK, 15 * stageSlotInfoSO.scaleDam, init: true);
        charStatSO.SetStat(CharStat.DEF, 20 * stageSlotInfoSO.scaleDam, init: true);
        charStatSO.SetStat(CharStat.Dodge, 15 * stageSlotInfoSO.scaleDam, init: true);
        charStatSO.SetStat(CharStat.Crit, 30 * stageSlotInfoSO.scaleDam, init: true);
    }
    protected override void TurnBeginSkill()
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

        if (_horrified)
        {
            charStatSO.SetStat(CharStat.ATK, 1.5f * stageSlotInfoSO.scaleDam * _modifier);
        }
        else if (!_horrified)
        {
            charStatSO.SetStat(CharStat.ATK, 1.5f * stageSlotInfoSO.scaleDam);
        }
        Attack();
    }

    protected override void TurnEndSkill()
    {
    }
    protected override void BeforeHitSkill(bool isCrit, EmotionState hitState)
    {
        if (_prepareFear && isCrit)
        {
            _prepareFear = false;
            _passiveEventChannel.RaiseEvent("PrepareFear", false);
        }
    }
    protected override void OnEmotionChange(EmotionState emotionState)
    {
        if (emotionState == EmotionState.Fear)
        {
            _horrified = true;
            _passiveEventChannel.RaiseEvent("Horrified", true);
            _passiveEventChannel.RaiseEvent("PrepareFear", false);
        }
        else
        {
            _prepareFear = false;
            _passiveEventChannel.RaiseEvent("PrepareFear", false);
        }
    }

    protected override void OnMissedAttack()
    {
        if (_horrified)
        {
            _horrified = false;
            emotionHandler.ChangeEmotion(EmotionState.Neutral);
            _passiveEventChannel.RaiseEvent("Horrified", false);
        }
    }
    
    
}
