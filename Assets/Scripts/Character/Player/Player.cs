using System;
using System.Collections.Generic;
using CustomObjectPool;
using Cysharp.Threading.Tasks;
using UnityEngine;


public class Player : CharacterBase
{
    public PlayerCardEffectController cardEffectController;
    [SerializeField] protected SpecialEffectEventChannel _specialEffectEventChannelSO;
    [SerializeField] protected FloatEventChannelSO _onBounceBackDmgSO;
    [SerializeField] protected StatBoostEventChannel _statBoostEventChannel;
    [SerializeField] protected AudioClipSO _dodgeSFX, _attackSFX, _hitSFX;
    [SerializeField] protected PlayAudioEventSO _playAudioEventSO;
    // Used for card effect.
    [SerializeField] protected VoidEventChannelSO _playerBeginTurnEventSO;
    [SerializeField] private VoidEventChannelSO _onPlayerEndTurnEventSO;

    [SerializeField] protected VoidEventChannelSO _onDodge;
    [SerializeField] protected EmotionPointSO _emotionPointSO;
    [SerializeField] private BoolEventChannelSO _onEndTurnWithoutUseCardEventSO;
    public FPInforSO fPInforSO;

    protected int _getHitAnimTrigger = Animator.StringToHash("getHit");
    protected int _atkAnimTrigger = Animator.StringToHash("atk");

    // Used to inactive atk button.
    public Action OnATKEnd;
    private bool isUsedCard = false;

    // Ref in Player class.
    [SerializeField] protected BoolEventChannelSO _activeChoicePanelEventSO;

    // PRIVATE FIELD
    // Used to store player data logs
    protected Dictionary<PlayerDataLog, float> _playerDataLog = new Dictionary<PlayerDataLog, float>()
    {
        { PlayerDataLog.HealthLastRound, 0 },
        { PlayerDataLog.DamageTakenLastRound, 0 }
    };

    // Used to store last round's emotion
    public EmotionState LastRoundEmotion { get; set; } = EmotionState.Neutral;
    protected override void Awake()
    {
        base.Awake();
        charStatSO.SetStat(CharStat.ATK, _emotionPointSO.BaseATK, init: true);
        charStatSO.SetStat(CharStat.DEF, _emotionPointSO.BaseDEF, init: true);
        charStatSO.SetStat(CharStat.Dodge, _emotionPointSO.BaseDodge, init: true);
        charStatSO.SetStat(CharStat.Crit, _emotionPointSO.BaseCrit, init: true);
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        _specialEffectEventChannelSO.OnSpecialEffectApplied += ReceiveSpecialEffect;
    }
    protected override void OnDisable()
    {
        base.OnDisable();
        _specialEffectEventChannelSO.OnSpecialEffectApplied -= ReceiveSpecialEffect;
    }

    #region Special Effect Handler
    private void ReceiveSpecialEffect(SpecialEffect specialEffect)
    {
        if (specialEffect == null) return;
        switch (specialEffect.effectType)
        {
            case SpecialEffectType.HealFromAttack:
                this.hpInforSO.OnChangeHPEvent?.Invoke(_playerDataLog[PlayerDataLog.DamageTakenLastRound]);
                break;
            case SpecialEffectType.Stun:
                canATK = false;
                break;
            default:
                Debug.LogWarning("<Player.cs>: Special effect type " + specialEffect.effectType + " not handled.");
                break;
        }
    }
    #endregion
    #region Get Data Log
    public float GetDataLog(PlayerDataLog type)
    {
        if (_playerDataLog.ContainsKey(type))
        {
            return _playerDataLog[type];
        }
        Debug.LogError("<Player.cs>: No data log found for type " + type);
        return -1;
    }
    #endregion
    #region Get Hit
    public override void GetHit(float inDamage, EmotionState emotionState)
    {
        float finalDamage = inDamage;
        if (emotionHandler.currentEmotion is SorrowEmotion)
        {
            finalDamage = (emotionHandler.currentEmotion as SorrowEmotion).ShareInDam(inDamage);
        }

        if (emotionHandler.currentEmotion.GetCurrentEmotion() == EmotionState.Despair)
        {
            (emotionHandler.currentEmotion as DespairEmotion).ApplyBloodLossWhenGetHit();
        }

        hpInforSO.isCrit = false;

        // Used to modify combat text pos.
        Vector3 offset = new Vector3(0.5f, 1f, 0);

        // float finalDamage = OnHitEvent?.Invoke(inDamage, emotionState) ?? inDamage;
        // if (finalDamage != inDamage) isOpposed = true;

        // Apply DEF to the final damage.
        finalDamage = CalDamManager.CalDamAfterDEF(charStatSO.GetStat(CharStat.DEF), finalDamage);

        // Check crit.
        if (Utils.GetPercent(playableListInforSO.enemy.charStatSO.GetStat(CharStat.Crit)))
        {
            // Increase damage by 25%.
            finalDamage += finalDamage * (GameConfig.CritIncDam / 100f);
            hpInforSO.isCrit = true;
        }

        // Check dodge.
        if (Utils.GetPercent(charStatSO.GetStat(CharStat.Dodge)))
        {
            // Player dodged the attack.
            // EmotionManager.OnDodgeEvent(emotionHandler);

            // Dodge animation.
            GetDodgeAnim(-2, 0.15f);

            PlaySFX(_dodgeSFX);

            // CombatText effect.
            ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
            .GetCombatTextEffect("Dodge", transform.position + offset * 3);

            _onDodge?.RaiseEvent();
            // Set latest damage taken to 0
            _playerDataLog[PlayerDataLog.DamageTakenLastRound] = 0;
            return; // No damage taken.
        }
        // Set the latest damage taken
        _playerDataLog[PlayerDataLog.DamageTakenLastRound] = finalDamage;

        // Hit animation.
        animator.SetTrigger(_getHitAnimTrigger);

        // Get hit effect.
        // HitEffectManager.Instance?
        ObjectPoolManager.GetPoolingObject<HitEffectManager>()?
        .GetHitEffect(transform.position + offset, isPlayer: true);

        // Apply the final damage to the player's health.
        finalDamage = CalDamManager.PurifyFinalDam(finalDamage);
        hpInforSO.OnChangeHPEvent?.Invoke(-finalDamage);

        // EmotionManager.OnHitEvent(emotionHandler);

        // Play hit sfx
        PlaySFX(_hitSFX);


    }

    public void BounceBackDmg(float inDamage)
    {
        if (_onBounceBackDmgSO == null)
        {
            Debug.LogError("<Player.cs>: _onBounceBackDmgSO is not assigned.");
            return;
        }
        this._onBounceBackDmgSO?.RaiseEvent(inDamage);
    }
    #endregion

    #region Use Card
    // Used to notify the UI to update.
    // The card being used will calls this method.
    public void IsUseCard()
    {
        isUsedCard = true;
        _onEndTurnWithoutUseCardEventSO.RaiseEvent(false);

    }
    #endregion



    #region Attack
    public override void HandleAtkRequest()
    {
        if (!canATK || cardEffectController.CheckStun()) return;

        canATK = false;
        animator.SetTrigger(_atkAnimTrigger);
        // Implement the logic for player attack.
        OnAttackEvent?.Invoke(charStatSO.GetStat(CharStat.ATK), emotionHandler.currentEmotion.GetCurrentEmotion());

        // Notify choice panel to inactive atk button.
        OnATKEnd?.Invoke();
        canATK = true;

        // Play attack sfx
        PlaySFX(_attackSFX);
    }
    #endregion

    #region Turn API
    public async override void BeginTurn()
    {
        // Debug.Log("player turn");
        LoggedCharTurnEvent.RaiseEvent(this);
        if (cardEffectController.CheckStun())
        {
            await UniTask.Delay(1000);
            EndTurn();
            return;
        }
        isUsedCard = false;
        // Implement the logic for beginning the player's turn.
        _playerBeginTurnEventSO.RaiseEvent();
        _onEndTurnWithoutUseCardEventSO.RaiseEvent(true);

        // Use if to avoid the context that changing to anger then suddenly change to sorrow.
        // Check face anger enemy.
        // if (!EmotionManager.OnFaceAngerEvent(emotionHandler, playableListInforSO.enemy.GetEmotionHandler()))
        // {
        //     // Check hp
        //     EmotionManager.OnLowHPEvent(emotionHandler, hpInforSO.currentHP, hpInforSO.maxHP);
        // }

        _activeChoicePanelEventSO.RaiseEvent(true);


    }

    public override void EndTurn()
    {
        // Handle end of turn logic for the player.
        _activeChoicePanelEventSO.RaiseEvent(false);
        turnEndEventSO.RaiseEvent();
        _onPlayerEndTurnEventSO.RaiseEvent();
        if (!isUsedCard) fPInforSO.HealFPEachTurn();
    }

    public override void Death()
    {
        base.Death();
        gameEndEventSO.RaiseEvent(false);
    }
    #endregion

    #region SFX

    protected virtual void PlaySFX(AudioClipSO audioClipSO)
    {
        if (audioClipSO == null) return;
        _playAudioEventSO.RaiseEvent(audioClipSO);
    }
    #endregion
}
