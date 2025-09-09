using System;
using UnityEngine;

[CreateAssetMenu(fileName = "CardEffectEventChannel", menuName = "Scriptable Objects/CardEffectEventChannel")]
public class CardEffectEventChannel : ScriptableObject
{
    public Action<ICardEffect> eventChannel;
    public void RaiseEvent(ICardEffect effect)
    {
        eventChannel?.Invoke(effect);
    }    
}