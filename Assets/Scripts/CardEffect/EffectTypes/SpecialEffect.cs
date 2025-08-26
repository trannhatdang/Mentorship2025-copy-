using UnityEngine;

public enum SpecialEffectType
{
    Stun
}
public class SpecialEffect : ICardEffect
{
    public bool isExpired { get; private set; } = false;
    public SpecialEffectType effectType;
    public int remainingRounds;
    public SpecialEffect(SpecialEffectType effectType, int rounds)
    {
        this.effectType = effectType;
        this.remainingRounds = rounds;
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
