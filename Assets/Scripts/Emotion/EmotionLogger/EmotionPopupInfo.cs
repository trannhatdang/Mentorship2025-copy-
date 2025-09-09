using System;
using System.Collections.Concurrent;
using Cysharp.Threading.Tasks;
using EmotionPopupInfoNS;
using UnityEngine;
public static class EmotionPopupInfoEvent
{
    public static Func<EmotionBase, bool, bool, float> OnDisplayEmotionPopupInfo;
    public static float RaiseEvent(EmotionBase emotion, bool isPlayer = false, bool hasEffect = true)
    {
        return (float)(OnDisplayEmotionPopupInfo?.Invoke(emotion, isPlayer, hasEffect));
    }
}
public class EmotionPopupInfo : MonoBehaviour
{
    [SerializeField] private Container _container;
    [SerializeField] private LineBG _lineBG;
    [SerializeField] private RectTransform _startPos, _midPos, _endPos;
    private ConcurrentQueue<Tuple<EmotionBase, bool, bool>> _eventQueue = new ConcurrentQueue<Tuple<EmotionBase, bool, bool>>();
    private bool _isDisplaying = false;
    private float _duration = 1.5f;
    private void Awake()
    {
        _container.gameObject.SetActive(false);
        _lineBG.gameObject.SetActive(false);
    }
    private void OnEnable()
    {
        EmotionPopupInfoEvent.OnDisplayEmotionPopupInfo += DisplayEmotionLogger;
    }
    private void OnDisable()
    {
        EmotionPopupInfoEvent.OnDisplayEmotionPopupInfo -= DisplayEmotionLogger;
    }
    private float DisplayEmotionLogger(EmotionBase emotionState, bool isPlayer = false, bool hasEffect = true)
    {
        _eventQueue.Enqueue(new Tuple<EmotionBase, bool, bool>(emotionState, isPlayer, hasEffect));
        if (!_isDisplaying)
        {
            HandleEventQueue();
        }
        return _duration;
    }
    private async void HandleEventQueue()
    {
        try
        {
            _isDisplaying = true;
            while (_eventQueue.TryDequeue(out var eventData))// item1 = emotionState, item2 = isPlayer, item3 = hasEffect.
            {
                if (eventData.Item3)// hasEffect == true.
                {
                    _lineBG.GetEffect(eventData.Item1.GetCurrentEmotion(), _duration);
                    _container.GetEffect(eventData.Item1.GetCurrentEmotion(), _startPos.position, _midPos.position, _endPos.position, _duration, eventData.Item2);
                    await UniTask.Delay(TimeSpan.FromSeconds(_duration), cancellationToken: this.GetCancellationTokenOnDestroy());
                }

                await eventData.Item1.RegisterEffect();
            }
            _isDisplaying = false;
        }
        catch (OperationCanceledException){}

    }
}
