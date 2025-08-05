
using System;
using CustomObjectPool;
using DG.Tweening;
using UnityEngine;

public class Player : CharacterBase
{

    // Used for card effect.
    [SerializeField] private VoidEventChannelSO _playerBeginTurnEventSO;
    public FPInforSO fPInforSO;
    private int _getHitAnimTrigger = Animator.StringToHash("getHit");

    // Used to inactive atk button.
    public Action OnATKEnd;

    // Ref in Player class.
    [SerializeField] private BoolEventChannelSO _activeChoicePanelEventSO;
    protected override void Awake()
    {
        base.Awake();
        charStatSO.SetStat(CharStat.ATK, 40, init: true);
        charStatSO.SetStat(CharStat.DEF, 25, init: true);
        charStatSO.SetStat(CharStat.Dodge, 20, init: true);
        charStatSO.SetStat(CharStat.Crit, 20, init: true);
    }

    #region Get Hit
    public override void GetHit(float inDamage, EmotionState emotionState)
    {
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
            ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
            .GetCombatTextEffect("Dodge", transform.position + offset * 3);
            return; // No damage taken.
        }

        // Apply the final damage to the player's health.
        hpInforSO.OnChangeHPEvent?.Invoke(-finalDamage);
        animator.SetTrigger(_getHitAnimTrigger);
        
        ObjectPoolManager.GetPoolingObject<HitEffectManager>()?
        .GetHitEffect(transform.position + offset, isPlayer: true);

        ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
        .GetCombatTextEffect((-finalDamage).ToString(), transform.position + offset * 3
                        , isOpposed: isOpposed, isCrit: isCrit);
        EmotionManager.OnHitEvent(emotionHandler);
	
	if(hpInforSO.currentHP <= 0)
	{
		Death();
	}
    }


    #endregion

    #region Attack
    public override void Attack()
    {
        if (!canATK) return;

        canATK = false;

        // Implement the logic for player attack.
        OnAttackEvent?.Invoke(charStatSO.GetStat(CharStat.ATK), emotionHandler.currentEmotion.GetCurrentEmotion());

        // Notify choice panel to inactive atk button.
        OnATKEnd?.Invoke();
        canATK = true;
    }
    #endregion

    #region Turn API
    public override void BeginTurn()
    {
        Debug.Log("player turn");
        // Implement the logic for beginning the player's turn.
        _playerBeginTurnEventSO.RaiseEvent();
        if (playableListInforSO.enemy.GetEmotionHandler().currentEmotion.GetCurrentEmotion() == EmotionState.Anger)
        {
            if (Utils.GetPercent(EmotionManager.FearFacedAngerPercent))
            {
                emotionHandler.Change2SorrowEmotion();
            }
        }
        _activeChoicePanelEventSO.RaiseEvent(true);
        EmotionManager.OnLowHPEvent(emotionHandler, hpInforSO.currentHP, hpInforSO.maxHP);
    }

    public override void EndTurn()
    {
        // Handle end of turn logic for the player.
        _activeChoicePanelEventSO.RaiseEvent(false);
        turnEndEventSO.RaiseEvent();
    }

    void Death()
    {
	gameEndEventSO.RaiseEvent(false);
    }
    #endregion

}
