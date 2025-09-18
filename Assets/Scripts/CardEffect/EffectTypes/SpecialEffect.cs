/*
SpecialEffect.cs
Represents a special effect that can be applied to a character.
*/
using UnityEngine;

public class SpecialEffect : ICardEffect
{
    public int remainingRounds { get; set; } // Number of rounds the effect lasts
    public bool isExpired { get; private set; } = false;
    public SpecialEffectType effectType { get; private set; }
    public float value { get; private set; }
    public BoostType boostType { get; private set; }

    // PRIVATE FIELD
    private bool isAppliedEachRound = false;
    public SpecialEffect(SpecialEffectType effectType, int rounds = 0, float value = 0, BoostType boostType = BoostType.Flat, bool isAppliedEachRound = false, bool roundAdjustmentForTurnOrder = false)
    {
        this.effectType = effectType;
        if (roundAdjustmentForTurnOrder)
            this.remainingRounds = rounds + 1; // As user call this, one round is skipped, so add one
        else
            this.remainingRounds = rounds;
        this.value = value;
        this.boostType = boostType;
        this.isAppliedEachRound = isAppliedEachRound;
    }

    public void ApplyEffect(CardEffectController controller)
    {
        controller._specialEffectEventChannel.RaiseEvent(this);
    }

    public void OnTurnStart(CardEffectController controller)
    {
        remainingRounds--;
        if (remainingRounds <= 0)
        {
            isExpired = true;
            OnExpire(controller);
        }
        if (isAppliedEachRound && !isExpired)
        {
            ApplyEffect(controller);
        }
    }
    public void OnExpire(CardEffectController controller)
    {
        // Implement effect expiration logic here
        isExpired = true;
        Debug.Log($"SpecialEffect: {effectType} has expired.");
    }

    public string ToStringEffect()
    {
        return $"SpecialEffect: {effectType.ToString()}, Value: {value}, Remaining Rounds: {remainingRounds}, BoostType: {boostType}, IsAppliedEachRound: {isAppliedEachRound}";
    }
    
}
