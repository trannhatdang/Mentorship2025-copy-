using System.Collections.Generic;
using CustomObjectPool;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class EnemyBase : CharacterBase
{
    // Event that invokes when the player bounces back the dmg to enemy
    // [SerializeField] protected CardEffectController _enemyCardEffectController;
    // [SerializeField] protected SpecialEffectEventChannel _specialEffectEventChannel; Use cardEffectController instead
    // [SerializeField] protected CardEffectController _cardEffectController;
    public EnemyCardEffectController cardEffectController;
    [SerializeField] protected GameObject _stunVFX;
    [SerializeField] protected StageSlotInfoSO stageSlotInfoSO;

    [SerializeField] protected SpecialEffectEventChannel _specialEffectEventChannel;
    [SerializeField] protected CardBaseEventChannelSO _onPlayerPlayedCard;
    [SerializeField] VoidEventChannelSO _onMissedAttack;
    // PRIVATE FIELD
    private Dictionary<EnemyDataLog, float> _enemyDataLog = new Dictionary<EnemyDataLog, float>()
    {
        { EnemyDataLog.HealthLastRound, 0 },
        { EnemyDataLog.DamageDealtLastRound, 0 }
    };
    protected override void Awake()
    {
        base.Awake();
        // For the tutorial enemy, keep the stats low
        float s = stageSlotInfoSO ? stageSlotInfoSO.scaleDam : 1f;
        charStatSO.SetStat(CharStat.ATK, 10 * s, init: true);
        charStatSO.SetStat(CharStat.DEF, 5 * s, init: true);

        // Set crit and dodge to 0
        charStatSO.SetStat(CharStat.Crit, 0, init: true);
        charStatSO.SetStat(CharStat.Dodge, 0, init: true);
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        _specialEffectEventChannel.OnSpecialEffectApplied += ReceiveSpecialEffect;
        emotionHandler.emotionStateEventChannelSO.EventChannel += OnEmotionChange;
        _onMissedAttack.EventChannel += OnMissedAttack;
        _onPlayerPlayedCard.EventChannel += OnPlayerPlayedCard;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        _specialEffectEventChannel.OnSpecialEffectApplied -= ReceiveSpecialEffect;
        emotionHandler.emotionStateEventChannelSO.EventChannel -= OnEmotionChange;
        _onMissedAttack.EventChannel -= OnMissedAttack;
        _onPlayerPlayedCard.EventChannel -= OnPlayerPlayedCard;
    }
    protected virtual void TurnBeginSkill() { }
    protected virtual void TurnEndSkill() { }
    protected virtual void BeforeHitSkill(bool isCrit, EmotionState hitState) { }
    protected virtual void AfterHitSkill(float finalDam, EmotionState currState) { }
    protected virtual void OnPlayerPlayedCard(CardBase card) { }
    protected virtual void OnMissedAttack() { }
    protected virtual void OnEmotionChange(EmotionState emo) { }

    #region GET DATA LOG
    public float GetDataLog(EnemyDataLog type)
    {
        if (_enemyDataLog.ContainsKey(type))
        {
            return _enemyDataLog[type];
        }
        Debug.LogError("<EnemyBase.cs>: No data log found for type " + type);
        return -1;
    }
    #endregion
    #region SPECIAL EFFECT
    private void ReceiveSpecialEffect(SpecialEffect effect)
    {
        switch (effect.effectType)
        {
            case SpecialEffectType.BounceBackDmg:
                ReceiveBounceBackDamage(effect.value);
                break;
            case SpecialEffectType.Stun:
                // Handled in CardEffectController and Attack() function of each enemy
                if (_stunVFX) _stunVFX.SetActive(true);
                else Debug.LogWarning("No stun VFX assigned to enemy.");
                break;
            case SpecialEffectType.EnemyBackToNeutral:
                this.emotionHandler.Change2NeutralEmotion();
                break;
            case SpecialEffectType.EmotionExchange:
                // emotion exchange is handled in the MirrorOfSoul card directly
                break;
            case SpecialEffectType.LoopBounceBackDmgWithHeal:
                ReceiveBounceBackDamage(effect.value);
                break;
            case SpecialEffectType.ReduceHP:
                hpInforSO.OnChangeHPEvent?.Invoke(-effect.value);
                break;
            default:
                break;
        }
    }
    private void ReceiveBounceBackDamage(float damage)
    {
        Debug.Log("<EnemyBase.cs>: Receiving bounce back damage: " + damage);
        animator.SetTrigger("Hit");
        hpInforSO.OnChangeHPEvent?.Invoke(damage);
        // if (hpInforSO.currentHP <= 0)
        // {
        //     Death();
        // }

        // Get hit effect.
        Vector3 offset = new Vector3(-1, 0, 0);
        ObjectPoolManager.GetPoolingObject<HitEffectManager>()?
        .GetHitEffect(transform.position + offset);

        // Display combat text.
        ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
        .GetCombatTextEffect((-damage).ToString("F1"), transform.position
                        , isOpposed: true, isCrit: false);
    }
    #endregion
    #region ATK
    public override void HandleAtkRequest()
    {
        // if (cardEffectController.CheckStun())
        // {
        //     Debug.Log("EnemyBase: Stunned, skipping attack.");
        //     canATK = false;
        // }
        // else
        // {
        //     canATK = true;
        //     if (_stunVFX) _stunVFX.SetActive(false);
        // }
        if (!canATK) return;

        canATK = false;
        // Implement the logic for enemy attack.
        animator.SetTrigger("Attack");
        OnAttackEvent?.Invoke(charStatSO.GetStat(CharStat.ATK)
                        , emotionHandler.currentEmotion.GetCurrentEmotion());

        canATK = true;
    }
    #endregion

    #region Turn API
    public async override void BeginTurn()
    {
        LoggedCharTurnEvent.RaiseEvent(this);
        // Use if to avoid the context that changing to anger then suddenly change to sorrow.
        // Check face anger enemy.
        // if (!EmotionManager.OnFaceAngerEvent(emotionHandler, playableListInforSO.enemy.GetEmotionHandler()))
        // {
        //     // Check hp
        //     EmotionManager.OnLowHPEvent(emotionHandler, hpInforSO.currentHP, hpInforSO.maxHP);
        // }

        if (cardEffectController.CheckStun())
        {
            Debug.Log("EnemyBase: Stunned, skipping attack.");
            // canATK = false;
            await UniTask.Delay(1000);
            EndTurn();
            return;
        }
        else
        {
            // canATK = true;
            if (_stunVFX) _stunVFX.SetActive(false);
        }

        // Implement the logic for beginning the enemy's turn.
        await UniTask.Delay(2000);
        TurnBeginSkill();
        await UniTask.Delay(1000);
        TurnEndSkill();
        await UniTask.Delay(1000);
        EndTurn();
    }


    public override void EndTurn()
    {
        // Handle end of turn logic for the enemy.

        TurnEndSkill();
        turnEndEventSO.RaiseEvent();
    }
    #endregion

    #region Hit
    public override void GetHit(float inDamage, EmotionState emotionState)
    {
        // Implement the logic for when the enemy gets hit.
        hpInforSO.isCrit = false;

        float finalDamage = inDamage;
        if (emotionHandler.currentEmotion is SorrowEmotion)
        {
            finalDamage = (emotionHandler.currentEmotion as SorrowEmotion).ShareInDam(inDamage);
        }

        // Apply DEF to the final damage.
        finalDamage = CalDamManager.CalDamAfterDEF(charStatSO.GetStat(CharStat.DEF), finalDamage);

        // Check crit.
        if (Utils.GetPercent(charStatSO.GetStat(CharStat.Crit)))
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
            GetDodgeAnim(2, 0.15f);
            ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
            .GetCombatTextEffect("Dodge", transform.position);
            return; // No damage taken.
        }

        BeforeHitSkill(hpInforSO.isCrit, emotionState);

        // Apply the final damage to the player's health.
        finalDamage = CalDamManager.PurifyFinalDam(finalDamage);
        hpInforSO.OnChangeHPEvent?.Invoke(-finalDamage);

        // Get hit anim.
        animator.SetTrigger("Hit");

        // Get hit effect.
        Vector3 offset = new Vector3(-1, 0, 0);
        ObjectPoolManager.GetPoolingObject<HitEffectManager>()?
        .GetHitEffect(transform.position + offset);

        // Display combat text.
        // ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
        // .GetCombatTextEffect((-finalDamage).ToString("F1"), transform.position
        //                 , isOpposed: isOpposed, isCrit: isCrit);

        // Get passive emotion change.
        // EmotionManager.OnHitEvent(emotionHandler);
        AfterHitSkill(finalDamage, emotionHandler.currentEmotion.GetCurrentEmotion());

        // if (hpInforSO.currentHP <= 0)
        // {
        //     Death();
        // }

    }
    public override async void Death()
    {

        base.Death();
        animator.SetTrigger("Death");
        await UniTask.Delay(1500);

        gameEndEventSO.RaiseEvent(true);

        stageSlotInfoSO.UnlockNextStage();
        stageSlotInfoSO.ScaleUp();

    }
    #endregion

    #region
    // protected virtual void GetPassiveEffect() 
    #endregion
}
