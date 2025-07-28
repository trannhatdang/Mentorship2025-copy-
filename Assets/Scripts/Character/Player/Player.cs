
using UnityEngine;

public class Player : CharacterBase
{
    [SerializeField] private GameObject _playerUI;
    public override void GetHit(float inDamage, EmotionState emotionState)
    {
        // Implement the logic for when the player gets hit.
        Debug.Log("Player got hit!");
        OnHitEvent?.Invoke(inDamage, emotionState);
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
    }

    public override void EndTurn()
    {
        // Handle end of turn logic for the player.
        _playerUI.SetActive(false);
        turnEndEventSO.RaiseEvent();
    }

    
}
