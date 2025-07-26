using System;
using UnityEngine;

[CreateAssetMenu(fileName = "BoolEventChannelSO", menuName = "Event Channel/BoolEventChannelSO")]
public class BoolEventChannelSO : ScriptableObject
{
    public Action<bool> EventChannel;
    public void RaiseEvent(bool value)
    {
        EventChannel?.Invoke(value);
    }
}