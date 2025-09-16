using UnityEngine;

public class PlayerCardEffectController : CardEffectController
{
    // Additional functionality specific to player card effects can be added here
    [SerializeField] private CardEffectEventChannel playerReceivedEffectEventChannel;
    public override void AddEffect(ICardEffect effect)
    {
        base.AddEffect(effect);
        playerReceivedEffectEventChannel?.RaiseEvent(effect);
    }

    // Check if the player currently has a DisArm effect
    public bool ContainDisArmEffect()
    {
        foreach (var effect in _activeEffects)
        {
            if (effect is SpecialEffect specialEffect && specialEffect.effectType == SpecialEffectType.DisArm)
            {
                return true;
            }
        }
        return false;
    }
}
