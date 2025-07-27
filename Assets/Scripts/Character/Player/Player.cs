using UnityEngine;

public class Player : CharacterBase
{
    public override void BeginTurn()
    {

    }

    public override void EndTurn()
    {
        // Handle end of turn logic for the player.

        turnEndEventSO.RaiseEvent();
    }

    
}
