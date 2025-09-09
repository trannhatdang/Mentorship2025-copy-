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
}
