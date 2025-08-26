using System.Collections.Generic;
using UnityEngine;

public class CardEffectController : MonoBehaviour
{
    public SpecialEffectEventChannel _specialEffectEventChannel;
    public VoidEventChannelSO onTurnStartEventChannelSO;
    public CharStatSO charStatSO;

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
        Debug.Log("CardEffectController: OnTurnStart");
        foreach (var effect in new List<ICardEffect>(_activeEffects))
        {
            effect.OnTurnStart(this);
            if (effect.isExpired)
            {
                Debug.Log("CardEffectController: Effect expired, removing.");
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
}
