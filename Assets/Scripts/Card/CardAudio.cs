using System;
using UnityEngine;
public static class CardAudioEvent
{
    public static Action EventChannel;
    public static void RaiseEvent()
    {
        EventChannel?.Invoke();
    }
}
public class CardAudio : MonoBehaviour
{
    public PlayAudioEventSO playAudioEventSO;
    public OneShotAudioClipSO CardSFX;
    private void OnEnable() {
        CardAudioEvent.EventChannel += PlaySFX;
    }
    private void OnDisable() {
        CardAudioEvent.EventChannel -= PlaySFX;
    }
    private void PlaySFX()
    {
        playAudioEventSO.RaiseEvent(CardSFX);
    }
}
