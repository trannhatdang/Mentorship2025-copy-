using System;
using UnityEngine;
[CreateAssetMenu(fileName = "PassiveEventChannelSO", menuName = "Event Channel/PassiveEventChannelSO")]
public class PassiveEventChannelSO : ScriptableObject
{
    public Action<string, int, bool> EventChannel;
    public void RaiseEvent(string name, int counter, bool val)
    {
        EventChannel?.Invoke(name, counter, val);
    }
}
