using System;
using UnityEngine;


[CreateAssetMenu(fileName = "PlayAudioEventSO", menuName = "Event Channel/Audio/PlayAudioEventSO")]
public class PlayAudioEventSO : ScriptableObject
{
    public Action<AudioClipSO> EventChannel;
    public void RaiseEvent(AudioClipSO audio)
    {
        EventChannel?.Invoke(audio);
    }
}