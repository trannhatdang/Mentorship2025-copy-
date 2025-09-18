using System;
using UnityEngine;

[CreateAssetMenu(fileName = "InterruptTNEventChannelSO", menuName = "Event Channel/InterruptTNEventChannelSO")]
public class InterruptTNEventChannelSO : ScriptableObject
{
    public Action<InterruptTN> EventChannel;
    public void RaiseEvent(InterruptTN value)
    {
        EventChannel?.Invoke(value);
    }
}
