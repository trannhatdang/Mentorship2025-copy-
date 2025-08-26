/*The interface that all card effects must sign and implement*/
using UnityEngine;

public interface ICardEffect
{
    void ApplyEffect(CardEffectController controller); // Called when the effect is applied
    void OnTurnStart(CardEffectController controller); // Called at the start of the player's turn
    void OnExpire(CardEffectController controller); // Called when the effect expires
    bool isExpired { get;  }
}

