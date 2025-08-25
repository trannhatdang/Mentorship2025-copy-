using UnityEngine;
using System;
using CustomObjectPool;
public class PlayerTutorial :CharacterBase 
{
    [SerializeField] private AudioClipSO _dodgeSFX, _attackSFX, _hitSFX;
    [SerializeField] private PlayAudioEventSO _playAudioEventSO;
    // Used for card effect.
    [SerializeField] private VoidEventChannelSO _playerBeginTurnEventSO;
    [SerializeField] private VoidEventChannelSO _onDodge;
    [SerializeField] private EmotionPointSO _emotionPointSO;
    public FPInforSO fPInforSO;
    private int _getHitAnimTrigger = Animator.StringToHash("getHit");

    // Used to inactive atk button.
    public Action OnATKEnd;
    public bool isUsedCard = false;

    // Ref in Player class.
    [SerializeField] private BoolEventChannelSO _activeChoicePanelEventSO;
    protected override void Awake()
    {
        base.Awake();
        charStatSO.SetStat(CharStat.ATK, _emotionPointSO.BaseATK, init: true);
        charStatSO.SetStat(CharStat.DEF, _emotionPointSO.BaseDEF, init: true);
        charStatSO.SetStat(CharStat.Dodge, _emotionPointSO.BaseDodge, init: true);
        charStatSO.SetStat(CharStat.Crit, _emotionPointSO.BaseCrit, init: true);
    }

    protected override void OnDisable()
    {
        base.OnDisable();
    }
    protected override void OnEnable()
    {
        base.OnEnable();
    }
    public override void GetHit(float inDamage, EmotionState emotionState)
    {
        Debug.Log("GetHit called in PlayerTutorial");
        bool isOpposed = false;
        bool isCrit = false;

        // Used to modify combat text pos.
        Vector3 offset = new Vector3(0.5f, 1f, 0);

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
        }

        // Check dodge.
        if (Utils.GetPercent(charStatSO.GetStat(CharStat.Dodge)))
        {
            // Player dodged the attack.
            EmotionManager.OnDodgeEvent(emotionHandler);
            GetDodgeAnim(-2, 0.15f);
            PlaySFX(_dodgeSFX);
            // CombatTextManager.Instance?
            ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
            .GetCombatTextEffect("Dodge", transform.position + offset * 3);
            _onDodge?.RaiseEvent();
            return; // No damage taken.
        }

        // Apply the final damage to the player's health.
        finalDamage = CalDamManager.PurifyFinalDam(finalDamage);
        hpInforSO.OnChangeHPEvent?.Invoke(-finalDamage);
        animator.SetTrigger(_getHitAnimTrigger);

        // Get hit effect.
        // HitEffectManager.Instance?
        ObjectPoolManager.GetPoolingObject<HitEffectManager>()?
        .GetHitEffect(transform.position + offset, isPlayer: true);

        // Get combat text effect.
        // CombatTextManager.Instance?
        ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
        .GetCombatTextEffect((-finalDamage).ToString("F1"), transform.position + offset * 3
                        , isOpposed: isOpposed, isCrit: isCrit);

        EmotionManager.OnHitEvent(emotionHandler);

        // Play hit sfx
        PlaySFX(_hitSFX);

        // For the tutorial, revive the player if HP drops to 0
        if (hpInforSO.currentHP <= 0)
        {
            hpInforSO.OnChangeHPEvent?.Invoke(hpInforSO.maxHP); // Revive the player for tutorial
            hpInforSO.OnEndChangeHPEvent?.Invoke();
        }
    }

    public override void BeginTurn()
    {
        Debug.Log("player turn");
        isUsedCard = false;
        // Implement the logic for beginning the player's turn.
        _playerBeginTurnEventSO.RaiseEvent();

        // Use if to avoid the context that changing to anger then suddenly change to sorrow.
        // Check face anger enemy.
        if (!EmotionManager.OnFaceAngerEvent(emotionHandler, playableListInforSO.enemy.GetEmotionHandler()))
        {
            // Check hp
            EmotionManager.OnLowHPEvent(emotionHandler, hpInforSO.currentHP, hpInforSO.maxHP);
        }

        _activeChoicePanelEventSO.RaiseEvent(true);


    }

    public override void EndTurn()
    {
        // Handle end of turn logic for the player.
        _activeChoicePanelEventSO.RaiseEvent(false);
        turnEndEventSO.RaiseEvent();
        if (!isUsedCard) fPInforSO.HealFPEachTurn();
    }

    public override void Attack()
    {
        if (!canATK) return;

        canATK = false;

        // Implement the logic for player attack.
        OnAttackEvent?.Invoke(charStatSO.GetStat(CharStat.ATK), emotionHandler.currentEmotion.GetCurrentEmotion());

        // Notify choice panel to inactive atk button.
        OnATKEnd?.Invoke();
        canATK = true;

        // Play attack sfx
        PlaySFX(_attackSFX);
    }
    protected virtual void PlaySFX(AudioClipSO audioClipSO)
    {
        if (audioClipSO == null) return;
        _playAudioEventSO.RaiseEvent(audioClipSO);
    }
}
