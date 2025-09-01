/*
SpecialEffect.cs
Represents a special effect that can be applied to a character.
*/
using UnityEngine;

public class SpecialEffect : ICardEffect
{
    public bool isExpired { get; private set; } = false;
    public SpecialEffectType effectType { get; private set; }
    public float value { get; private set; }
    public int remainingRounds { get; private set; }
    public SpecialEffect(SpecialEffectType effectType, int rounds = 0, float value = 0)
    {
        this.effectType = effectType;
        this.remainingRounds = rounds + 1; // As user call this, one round is skipped, so add one
        this.value = value;
    }

    public void ApplyEffect(CardEffectController controller)
    {
        controller._specialEffectEventChannel.RaiseEvent(this); 
    }

    public void OnTurnStart(CardEffectController controller)
    {
        remainingRounds--;
        if (remainingRounds < 0)
        {
            isExpired = true;
            OnExpire(controller);
        }
    }
    public void OnExpire(CardEffectController controller)
    {
        // Implement effect expiration logic here
        Debug.Log($"SpecialEffect: {effectType} has expired.");
    }
}
