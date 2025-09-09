using System;
using UnityEngine;

[CreateAssetMenu(fileName = "CardBaseEventChannelSO", menuName = "Event Channel/CardBaseEventChannelSO")]
public class CardBaseEventChannelSO : ScriptableObject
{
    public Action<CardBase> EventChannel;
    public void RaiseEvent(CardBase value)
    {
        EventChannel?.Invoke(value);
    }
}
