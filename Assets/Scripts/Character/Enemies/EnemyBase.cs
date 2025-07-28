using Cysharp.Threading.Tasks;
using Unity.Android.Gradle.Manifest;
using UnityEngine;

public class EnemyBase : CharacterBase
{
    public override void Attack()
    {
        // Implement the logic for enemy attack.
        Debug.Log("Enemy attacks!");
        OnAttackEvent?.Invoke(10, emotionHandler.currentEmotion.GetCurrentEmotion());
    }

    public async override void BeginTurn()
    {
        // Implement the logic for beginning the enemy's turn.
        Debug.Log("Enemy's turn begins.");
        await UniTask.Delay(2000);
        EndTurn(); // Automatically end the turn after a delay for demonstration purposes
    }

    public override void EndTurn()
    {
        // Handle end of turn logic for the enemy.

        turnEndEventSO.RaiseEvent();
    }

    public override void GetHit(float inDamage, EmotionState emotionState)
    {
        // Implement the logic for when the enemy gets hit.
        Debug.Log("Enemy got hit!");
        OnHitEvent?.Invoke(inDamage, emotionState);
    }
}
