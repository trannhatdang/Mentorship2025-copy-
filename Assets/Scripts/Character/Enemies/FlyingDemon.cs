using UnityEngine;
public class FlyingDemon : EnemyBase
{
    private bool _prepareFear = false;
    private bool _horrified = false;
    private float _modifier = 10f;
    [SerializeField] private PlayableListInforSO _playableListInfoSO;
    [SerializeField] private VoidEventChannelSO _onRoundStartEventSO;

    protected override void Awake()
    {
        base.Awake();
        charStatSO.SetStat(CharStat.ATK, 15 * stageSlotInfoSO.scaleDam, init: true);
        charStatSO.SetStat(CharStat.DEF, 20 * stageSlotInfoSO.scaleDam, init: true);
        charStatSO.SetStat(CharStat.Dodge, 15 * stageSlotInfoSO.scaleDam, init: true);
        charStatSO.SetStat(CharStat.Crit, 30 * stageSlotInfoSO.scaleDam, init: true);
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        _onRoundStartEventSO.EventChannel += OnPassiveEffect;
    }
    protected override void OnDisable()
    {
        base.OnDisable();
        _onRoundStartEventSO.EventChannel -= OnPassiveEffect;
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
            // charStatSO.SetStat(CharStat.ATK, 1.5f * stageSlotInfoSO.scaleDam * _modifier);
            cardEffectController.AddEffect(new StatBoost(CharStat.ATK, 2f * stageSlotInfoSO.scaleDam * _modifier, BoostType.Percentage, 2));
        }
        else if (!_horrified)
        {
            // charStatSO.SetStat(CharStat.ATK, 1.5f * stageSlotInfoSO.scaleDam);
            cardEffectController.AddEffect(new StatBoost(CharStat.ATK, 2f * stageSlotInfoSO.scaleDam, BoostType.Percentage, 2));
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
            _passiveEventChannel.RaiseEvent("Horrified", false);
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

    protected void OnPassiveEffect()
    {
        // EmotionState playerEmotion = _playableListInfoSO.player.GetEmotionHandler().currentEmotion.GetCurrentEmotion();
        // EmotionState enemyEmotion = _playableListInfoSO.enemy.GetEmotionHandler().currentEmotion.GetCurrentEmotion();

        // if (playerEmotion == EmotionState.Anger
        // || playerEmotion == EmotionState.Rage
        // && EmotionManager.OnFaceAnger())
        // {
        //     Debug.LogWarning("passive change.");
        //     emotionHandler.Change2FearEmotion();
        // }

        // if (enemyEmotion == EmotionState.Anger
        // && EmotionManager.OnFaceAnger())
        // {
        //     Debug.LogWarning("passive change.");
        //     _playableListInfoSO.player.GetEmotionHandler().Change2FearEmotion();
        // }
    }
    
}
