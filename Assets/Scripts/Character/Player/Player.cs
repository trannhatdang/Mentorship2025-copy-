
using CustomObjectPool;
using DG.Tweening;
using UnityEngine;

public class Player : CharacterBase
{

    // Used for card effect.
    [SerializeField] private VoidEventChannelSO _playerBeginTurnEventSO;
    public FPInforSO fPInforSO;
    private int _getHitAnimTrigger = Animator.StringToHash("getHit");

    // Ref in Player class.
    [SerializeField] private BoolEventChannelSO _activeChoicePanelEventSO;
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
        bool isOpposed = false;
        bool isCrit = false;

        float finalDamage = OnHitEvent?.Invoke(inDamage, emotionState) ?? inDamage;
        if (finalDamage != inDamage) isOpposed = true;

        // Apply DEF to the final damage.
        finalDamage -= charStatSO.GetStat(CharStat.DEF);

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
            .GetCombatTextEffect("Dodge", transform.position);
            return; // No damage taken.
        }

        // Apply the final damage to the player's health.
        hpInforSO.OnChangeHPEvent?.Invoke(-finalDamage);
        animator.SetTrigger(_getHitAnimTrigger);
        Vector3 offset = new Vector3(0, 1f, 0);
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
        // Implement the logic for player attack.
        OnAttackEvent?.Invoke(charStatSO.GetStat(CharStat.ATK), emotionHandler.currentEmotion.GetCurrentEmotion());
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
