/*
CardEffectController.cs
The main effect controller for cards effects.
*/
using System.Collections.Generic;
using UnityEngine;

public class CardEffectController : MonoBehaviour
{
    // Event channels fired when a special effect is applied (not needed yet, so commented out)
    public SpecialEffectEventChannel _specialEffectEventChannel;

    // Event channel fired when a round starts
    public VoidEventChannelSO onTurnStartEventChannelSO;

    // charStatSO of the current playable (player, enemy)
    public CharStatSO charStatSO;

    // hpInfoSO of the current playable (player, enemy)
    public HPInforSO hpInfoSO;

    // List of current active card effects
    private List<ICardEffect> _activeEffects = new List<ICardEffect>();

    // Emotion handler of player or enemy for emotion lock
    public EmotionHandler characterEmotionHandler;

    void OnEnable()
    {
        onTurnStartEventChannelSO.EventChannel += OnTurnStart;
    }
    void OnDisable()
    {
        onTurnStartEventChannelSO.EventChannel -= OnTurnStart;
    }
    public void AddEffect(ICardEffect effect)
    {
        _activeEffects.Add(effect);
        // The hp change effect should only be applied each round only
        if (effect is HPChange hp)
        {
            return;
        }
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
        return _activeEffects.Exists(effect => effect is SpecialEffect specialEffect && specialEffect.effectType == SpecialEffectType.Stun);
    }
}
