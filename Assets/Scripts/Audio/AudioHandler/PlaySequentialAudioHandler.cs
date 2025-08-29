using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;


public class PlaySequentialAudioHandler : AudioSourceHandler
{
    private float _curClipLength;
    private bool _playAudioLock = false;
    private float _fadeOutWhenDisableDuration = 2f;
    private CancellationTokenSource _cancelAudio;
    protected override void Awake()
    {
        base.Awake();
        audioSource.playOnAwake = true;
    }
    protected override void OnEnable()
    {
        base.OnEnable();
        _playAudioLock = false;
        audioSource.volume = audioVolume;
    }
    protected override void OnDisable()
    {
        try
        {
            base.OnDisable();
            _cancelAudio?.Cancel();
            _cancelAudio?.Dispose();
            _cancelAudio = null;

            // DOTween.To(() => audioSource.volume, x => audioSource.volume = x, 0f, _fadeOutWhenDisableDuration)
            // .OnComplete(() =>
            // {
            //     audioSource.volume = audioVolume; // Reset volume after fade out
            //     _playAudioLock = false;
            //     audioSource.Stop();
            // });
        }
        catch (OperationCanceledException)
        {
            Debug.LogWarning("PlaySequentialAudioHandler OnDisable was cancelled.");
        }
    }
    private void OnDestroy()
    {
        DOTween.Kill(this);
        _cancelAudio?.Cancel();
        _cancelAudio?.Dispose();
        _cancelAudio = null;
    }

    protected override void PlayAudio(AudioClipSO audioClipSO)
    {
        //Stop any previous sequence
        _cancelAudio?.Cancel();
        _cancelAudio?.Dispose();
        _cancelAudio = new CancellationTokenSource();
        // _playAudioLock = false;
        audioSource.Stop();

        base.PlayAudio(audioClipSO);

        // _playAudioLock = true;
        PlaySequence(audioClipSO);

    }
    private async void PlaySequence(AudioClipSO audioClipSO)
    {
        try
        {
            // while (_playAudioLock)
            // {
            //     Debug.Log("Playing clip: " + audioClipSO.name);
            //     var clip = audioClipSO.GetAudioClip();
            //     _curClipLength = clip.length;
            //     audioSource.PlayOneShot(clip);
            //     if (!_playAudioLock) break;
            //     await UniTask.Delay(TimeSpan.FromSeconds(_curClipLength), cancellationToken: this.GetCancellationTokenOnDestroy());
            // }
            while (!_cancelAudio.Token.IsCancellationRequested)
            {
                Debug.Log("Playing clip: " + audioClipSO.name);
                var clip = audioClipSO.GetAudioClip();
                _curClipLength = clip.length;
                audioSource.PlayOneShot(clip);
                await UniTask.Delay(TimeSpan.FromSeconds(_curClipLength), cancellationToken: _cancelAudio.Token);
            }
        }
        catch (OperationCanceledException)
        {
        }


    }
}
