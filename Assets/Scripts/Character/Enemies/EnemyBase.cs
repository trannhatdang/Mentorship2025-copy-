using CustomObjectPool;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class EnemyBase : CharacterBase
{
    // Event that invokes when the player bounces back the dmg to enemy
    [SerializeField] protected FloatEventChannelSO _onBounceBackDmgSO;
    // [SerializeField] protected CardEffectController _enemyCardEffectController;
    // [SerializeField] protected SpecialEffectEventChannel _specialEffectEventChannel; Use cardEffectController instead
    // [SerializeField] protected CardEffectController _cardEffectController;
    [SerializeField] protected StageSlotInfoSO stageSlotInfoSO;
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
        _onBounceBackDmgSO.EventChannel += ReceiveBounceBackDamage;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        _onBounceBackDmgSO.EventChannel -= ReceiveBounceBackDamage;
    }
    public virtual void TurnBeginSkill() { }
    public virtual void TurnEndSkill() { }
    public virtual void BeforeHitSkill(bool isOpposed, bool isCrit, EmotionState hitState) { }
    public virtual void AfterHitSkill(EmotionState currState) { }

    #region ATK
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
    #endregion

    #region Turn API
    public async override void BeginTurn()
    {
        TurnBeginSkill();

        // Use if to avoid the context that changing to anger then suddenly change to sorrow.
        // Check face anger enemy.
        // if (!EmotionManager.OnFaceAngerEvent(emotionHandler, playableListInforSO.enemy.GetEmotionHandler()))
        // {
        //     // Check hp
        //     EmotionManager.OnLowHPEvent(emotionHandler, hpInforSO.currentHP, hpInforSO.maxHP);
        // }

        // Implement the logic for beginning the enemy's turn.
        await UniTask.Delay(2000);
        Attack();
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
    private void ReceiveBounceBackDamage(float damage)
    {
        if (_onBounceBackDmgSO == null)
        {
            Debug.LogError("<EnemyBase.cs>: _onBounceBackDmgSO is not assigned.");
            return;
        }
        animator.SetTrigger("Hit");
        hpInforSO.OnChangeHPEvent?.Invoke(-damage);
        if (hpInforSO.currentHP <= 0)
        {
            _ = Death();
        }
    }
    public override void GetHit(float inDamage, EmotionState emotionState)
    {
        // Implement the logic for when the enemy gets hit.
        bool isOpposed = false;
        bool isCrit = false;

        float finalDamage = OnHitEvent?.Invoke(inDamage, emotionState) ?? inDamage;
        if (finalDamage != inDamage)
        {
            isOpposed = true;
        }
        else
        {
            finalDamage = 0.1f * finalDamage;
        }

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
            // EmotionManager.OnDodgeEvent(emotionHandler);
            GetDodgeAnim(2, 0.15f);
            ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
            .GetCombatTextEffect("Dodge", transform.position);
            return; // No damage taken.
        }

        BeforeHitSkill(isOpposed, isCrit, emotionState);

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
        AfterHitSkill(emotionHandler.currentEmotion.GetCurrentEmotion());

        if (hpInforSO.currentHP <= 0)
        {
            _ = Death();
        }

    }
    protected virtual async UniTask Death()
    {
        animator.SetTrigger("Death");
        await UniTask.Delay(1500);

        gameEndEventSO.RaiseEvent(true);

        stageSlotInfoSO.UnlockNextStage();
        stageSlotInfoSO.ScaleUp();

    }
    #endregion

}
