
using UnityEngine;

public class Player : CharacterBase
{
    [SerializeField] private GameObject _playerUI;
    protected override void Awake()
    {
        base.Awake();
        charStatSO.SetStat(CharStat.ATK, 10);
        charStatSO.SetStat(CharStat.DEF, 5);
        charStatSO.SetStat(CharStat.Dodge, 3);
        charStatSO.SetStat(CharStat.Crit, 20);
    }
    private void Start()
    {
        _playerUI.SetActive(false);
    }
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
        
        
    }
    public override void Attack()
    {
        // Implement the logic for player attack.
        Debug.Log("Player attacks!");
        OnAttackEvent?.Invoke(10, emotionHandler.currentEmotion.GetCurrentEmotion());
    }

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

    
}
