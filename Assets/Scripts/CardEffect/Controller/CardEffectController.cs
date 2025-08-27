/*
CardEffectController.cs
The main effect controller for cards effects.
*/
using System.Collections.Generic;
using UnityEngine;

public class CardEffectController : MonoBehaviour
{
    // Event channels fired when a special effect is applied (not needed yet, so commented out)
    // public SpecialEffectEventChannel _specialEffectEventChannel;

    // Event channel fired when a round starts
    public VoidEventChannelSO onTurnStartEventChannelSO;

    // charStatSO of the current playable (player, enemy)
    public CharStatSO charStatSO;

    // List of current active card effects
    private List<ICardEffect> _activeEffects = new List<ICardEffect>();

    void OnEnable()
    {
        onTurnStartEventChannelSO.EventChannel += OnTurnStart;
    }
    public void AddEffect(ICardEffect effect)
    {
        _activeEffects.Add(effect);
        effect.ApplyEffect(this);
    }

    public void OnTurnStart()
    {
        foreach (var effect in new List<ICardEffect>(_activeEffects))
        {
            effect.OnTurnStart(this);
            if (effect.isExpired)
            {
                RemoveEffect(effect);
            }
        }
    }

    public void RemoveEffect(ICardEffect effect)
    {
        if (_activeEffects.Contains(effect))
        {
            effect.OnExpire(this);
            _activeEffects.Remove(effect);
        }
    }

    public bool CheckStun()
    {
        for (int i = 0; i < _activeEffects.Count; i++)
        {
            if (_activeEffects[i] is SpecialEffect specialEffect && specialEffect.effectType == SpecialEffectType.Stun)
            {
                return true;
            }
        }
        return false;
    }
}
