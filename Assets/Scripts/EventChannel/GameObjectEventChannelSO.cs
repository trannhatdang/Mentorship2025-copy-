using System;
using UnityEngine;


[CreateAssetMenu(fileName = "GameObjectEventChannelSO", menuName = "Event Channel/GameObjectEventChannelSO")]
public class GameObjectEventChannelSO : ScriptableObject
{
    public Action<GameObject> EventChannel;
    public void RaiseEvent(GameObject value)
    {
        EventChannel?.Invoke(value);
    }
}