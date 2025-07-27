using UnityEngine;

public class EnemyBase : CharacterBase
{
    public override void BeginTurn()
    {

    }

    public override void EndTurn()
    {
        // Handle end of turn logic for the enemy.

        turnEndEventSO.RaiseEvent();
    }

}
