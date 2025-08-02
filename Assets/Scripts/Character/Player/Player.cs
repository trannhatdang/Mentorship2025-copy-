
using CustomObjectPool;
using DG.Tweening;
using UnityEngine;

public class Player : CharacterBase
{
    [SerializeField] private ChoicePanel _choicePanel;
    private int _getHitAnimTrigger = Animator.StringToHash("getHit");
    
    protected override void Awake()
    {
        base.Awake();
        charStatSO.SetStat(CharStat.ATK, 40);
        charStatSO.SetStat(CharStat.DEF, 25);
        charStatSO.SetStat(CharStat.Dodge, 20);
        charStatSO.SetStat(CharStat.Crit, 20);

        
    }

    #region Get Hit
    public override void GetHit(float inDamage, EmotionState emotionState)
    {
        Debug.Log("Player got hit!");

        EmotionManager.OnHitEvent(emotionHandler);

        float finalDamage = OnHitEvent?.Invoke(inDamage, emotionState) ?? inDamage;

        // Check crit.
        if (Utils.GetPercent(charStatSO.GetStat(CharStat.Crit)))
        {
            // Increase damage by 25%.
            finalDamage += finalDamage * (GameConfig.CritIncDam / 100f);
            Debug.Log("Critical hit!");
        }

        // Check dodge.
        if (Utils.GetPercent(charStatSO.GetStat(CharStat.Dodge)))
        {
            // Player dodged the attack.
            Debug.Log("Player dodged the attack!");
            EmotionManager.OnDodgeEvent(emotionHandler);
            GetDodgeAnim(-2, 0.15f);
            return; // No damage taken.
        }

        // Apply the final damage to the player's health.
        hpInforSO.OnChangeHPEvent?.Invoke(-finalDamage);
        animator.SetTrigger(_getHitAnimTrigger);
        Vector3 offset = new Vector3(0, 1f, 0);
        ObjectPoolManager.GetPoolingObject<HitEffectManager>()?
        .GetHitEffect(transform.position + offset, isPlayer: true);
    }

    
    #endregion

    #region Attack
    public override void Attack()
    {
        // Implement the logic for player attack.
        Debug.Log("Player attacks!");
        OnAttackEvent?.Invoke(10, emotionHandler.currentEmotion.GetCurrentEmotion());
    }
    #endregion

    #region Turn API
    public override void BeginTurn()
    {
        // Implement the logic for beginning the player's turn.
        Debug.Log("Player's turn begins.");
        _choicePanel.TurnOnNeutralChoiceMode();
        EmotionManager.OnLowHPEvent(emotionHandler, hpInforSO.currentHP, hpInforSO.maxHP);
    }

    public override void EndTurn()
    {
        // Handle end of turn logic for the player.
        _choicePanel.TurnOffNeutralChoiceMode();
        turnEndEventSO.RaiseEvent();
    }
    #endregion
    
}
