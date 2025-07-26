using UnityEngine;

using System;

[CreateAssetMenu(fileName = "VoidEventChannelSO", menuName = "Event Channel/VoidEventChannelSO")]
public class VoidEventChannelSO : ScriptableObject
{
    public Action EventChannel;
    public void RaiseEvent()
    {
        EventChannel?.Invoke();
    }
}