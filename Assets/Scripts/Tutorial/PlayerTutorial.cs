using UnityEngine;
using System;
using CustomObjectPool;
public class PlayerTutorial : Player
{
    protected override void OnEnable()
    {
        base.OnEnable();
        _statBoostEventChannel.EventChannel += OnStatBoost;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        _statBoostEventChannel.EventChannel -= OnStatBoost;
    }

    private void OnStatBoost(StatBoost statBoost)
    {
        _cardEffectController.AddEffect(statBoost);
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

    public override void EndTurn()
    {
        base.EndTurn();
        // heal full fp each turn in tutorial
        fPInforSO.OnChangeFPEvent(fPInforSO.maxFP);
        fPInforSO.OnEndChangeFPEvent?.Invoke();

        // heal full hp each turn in tutorial
        hpInforSO.OnChangeHPEvent(hpInforSO.maxHP);
        hpInforSO.OnEndChangeHPEvent?.Invoke();
    }
}
