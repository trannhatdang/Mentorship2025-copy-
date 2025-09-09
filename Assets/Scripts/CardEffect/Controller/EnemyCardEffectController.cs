using UnityEngine;

public class EnemyCardEffectController : CardEffectController
{
    // Additional functionality specific to enemy card effects can be added here
    [SerializeField] private CardEffectEventChannel enemyReceivedEffectEventChannel;
    public override void AddEffect(ICardEffect effect)
    {
        base.AddEffect(effect);
        enemyReceivedEffectEventChannel?.RaiseEvent(effect);
    }
}
