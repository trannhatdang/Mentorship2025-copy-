using System;
using UnityEngine;

[CreateAssetMenu(fileName = "CardInfoEventChannelSO", menuName = "Event Channel/CardInfoEventChannelSO")]
public class CardInfoEventChannelSO : ScriptableObject
{
    public Action<CardInfoSO> EventChannel;
    public void RaiseEvent(CardInfoSO value)
    {
        EventChannel?.Invoke(value);
    }
}
