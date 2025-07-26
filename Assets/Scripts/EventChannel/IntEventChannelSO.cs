using System;
using UnityEngine;


[CreateAssetMenu(fileName = "IntEventChannelSO", menuName = "Event Channel/IntEventChannelSO")]
public class IntEventChannelSO : ScriptableObject {
    public Action<int> EventChannel;
    public void RaiseEvent(int value) {
        EventChannel?.Invoke(value);
    }
}
