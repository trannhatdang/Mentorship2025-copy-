using System;
using UnityEngine;
[CreateAssetMenu(fileName = "FloatEventChannelSO", menuName = "Event Channel/FloatEventChannelSO")]
public class FloatEventChannelSO : ScriptableObject
{
    public Action<float> EventChannel;
    public void RaiseEvent(float value)
    {
        EventChannel?.Invoke(value);
    }
}