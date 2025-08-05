using System;
using UnityEngine;
[CreateAssetMenu(fileName = "PassiveEventChannelSO", menuName = "Event Channel/PassiveEventChannelSO")]
public class PassiveEventChannelSO : ScriptableObject
{
    public Action<string, bool, int> EventChannel;
    public void RaiseEvent(string name, bool val, int counter = 0)
    {
        EventChannel?.Invoke(name, val, counter);
    }
}
