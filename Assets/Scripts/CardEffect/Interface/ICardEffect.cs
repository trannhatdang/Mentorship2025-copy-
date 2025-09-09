/*The interface that all card effects must sign and implement*/
using UnityEngine;

public interface ICardEffect
{
    public int remainingRounds{ get; set; } // Number of rounds the effect lasts
    void ApplyEffect(CardEffectController controller); // Called when the effect is applied
    void OnTurnStart(CardEffectController controller); // Called at the start of the player's turn
    void OnExpire(CardEffectController controller); // Called when the effect expires
    public string ToStringEffect(); // Returns a string representation of the effect
    bool isExpired { get;  }
}

