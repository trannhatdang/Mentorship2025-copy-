using System;
using UnityEngine;
[CreateAssetMenu(fileName = "EmotionStateEventChannelSO", menuName = "Event Channel/EmotionStateEventChannelSO")]
public class EmotionStateEventChannelSO : ScriptableObject
{
    public Action<EmotionState> EventChannel;
    public void RaiseEvent(EmotionState value)
    {
        EventChannel?.Invoke(value);
    }
}