using System;
using UnityEngine;
[CreateAssetMenu(fileName = "StatBoostEventChannelSO", menuName = "Event Channel/StatBoostEventChannelSO")]
public class StatBoostEventChannel : ScriptableObject 
{
    public Action<StatBoost> EventChannel;
    public void RaiseEvent(StatBoost statBoost)
    {
        EventChannel?.Invoke(statBoost);
    }
}
