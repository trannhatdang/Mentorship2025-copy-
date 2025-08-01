
using UnityEngine;

public class Player : CharacterBase
{
    [SerializeField] private GameObject _playerUI;
    private int _getHitAnimTrigger = Animator.StringToHash("getHit");
    private SpriteRenderer _sprtRenderer;
    protected override void Awake()
    {
        base.Awake();
        charStatSO.SetStat(CharStat.ATK, 10);
        charStatSO.SetStat(CharStat.DEF, 5);
        charStatSO.SetStat(CharStat.Dodge, 3);
        charStatSO.SetStat(CharStat.Crit, 20);

        _sprtRenderer = GetComponent<SpriteRenderer>();
    }
    private void Start()
    {
        _playerUI.SetActive(false);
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
            return; // No damage taken.
        }

        // Apply the final damage to the player's health.
        hpInforSO.OnChangeHPEvent?.Invoke(-finalDamage);
        animator.SetTrigger(_getHitAnimTrigger);
    }

    // Used in anim clip event.
    public void BeginHitEffect()
    {
        _sprtRenderer.color = Color.red;
        CamShakeEvent.RaiseEvent(0.5f, 0.5f);
        
    }
    public void EndHitEffect()
    {
        _sprtRenderer.color = Color.white;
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
        _playerUI.SetActive(true);
        EmotionManager.OnLowHPEvent(emotionHandler, hpInforSO.currentHP, hpInforSO.maxHP);
    }

    public override void EndTurn()
    {
        // Handle end of turn logic for the player.
        _playerUI.SetActive(false);
        turnEndEventSO.RaiseEvent();
    }
    #endregion
    
}
