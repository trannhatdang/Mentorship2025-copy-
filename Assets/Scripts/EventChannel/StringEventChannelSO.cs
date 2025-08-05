using System;
using UnityEngine;
[CreateAssetMenu(fileName = "StringEventChannelSO", menuName = "Event Channel/StringEventChannelSO")]
public class StringEventChannelSO : ScriptableObject
{
    public Action<String> EventChannel;
    public void RaiseEvent(String value)
    {
        EventChannel?.Invoke(value);
    }
}
