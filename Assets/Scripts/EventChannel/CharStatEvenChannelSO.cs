using System;
using UnityEngine;
[CreateAssetMenu(fileName = "CharStatEventChannelSO", menuName = "Event Channel/CharStatEventChannelSO")]
public class CharStatEventChannelSO : ScriptableObject
{
    public Action<CharStatSO> EventChannel;
    public void RaiseEvent(CharStatSO value)
    {
        EventChannel?.Invoke(value);
    }
}