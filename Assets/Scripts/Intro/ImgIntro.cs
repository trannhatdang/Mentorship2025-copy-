using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Unity.Android.Gradle.Manifest;
using UnityEngine;

public class ImgIntro : MonoBehaviour
{
    public enum Direction
    {
        FromLeftToRight,
        FromRightToLeft
    }

    [Header("Positions")]
    [SerializeField] private float _leftPos = -830f;
    [SerializeField] private float _midPos = 0f;
    [SerializeField] private float _rightPos = 830f;

    [Header("Timings")]
    [SerializeField] private float _startDelay = 0.25f;
    [SerializeField] private float _endDelay = 50f;

    [Header("References")]
    [SerializeField] private EmotionIntro _emotionIntro;

    [Header("Settings")]
    [SerializeField] private Direction _direction;

    private Sequence _sequence;
    private RectTransform _rectTransform;

    private void OnEnable()
    {
        _emotionIntro.OnImgIntroDone += EndMove;
    }
    private void OnDisable()
    {
        _emotionIntro.OnImgIntroDone -= EndMove;
    }
    public void Init()
    {
        _rectTransform = GetComponent<RectTransform>();
        _sequence?.Kill();
        float initialPos = (_direction == Direction.FromLeftToRight) ? _leftPos : _rightPos;
        _rectTransform.anchoredPosition = new Vector2(initialPos, _rectTransform.anchoredPosition.y);
    }

    public void GetEffect()
    {
        float endPos = (_direction == Direction.FromLeftToRight) ? _rightPos : _leftPos;
        CreateMovementSequence(endPos);
    }

    private void CreateMovementSequence(float endPos)
    {
        if (_rectTransform == null) { Init(); }

        _sequence?.Kill();

        // float callbackDelay = _showDelay / 3f; // Fire the event 1/3 of the way into the pause.
        // float remainingShowDelay = _showDelay - callbackDelay;

        _sequence = DOTween.Sequence();

        _sequence.Append(_rectTransform.DOAnchorPosX(_midPos, _startDelay).SetEase(Ease.InOutQuad))
        .Append(_rectTransform.DOAnchorPosX(endPos, _endDelay));

        _ = OnNextImgEvent(_startDelay + 0.5f);
        // .AppendInterval(callbackDelay)
        // .AppendCallback(() =>
        // {
        //     _emotionIntro.OnImgIntroNext?.Invoke();
        // })

        // .AppendInterval(remainingShowDelay);

    }
    private void EndMove()
    {
        _sequence?.Kill();
        _sequence = DOTween.Sequence();
        float endPos = (_direction == Direction.FromLeftToRight) ? _rightPos : _leftPos;
        _sequence.Append(_rectTransform.DOAnchorPosX(endPos, _startDelay)).SetEase(Ease.InOutQuad);
    }
    private void OnDestroy()
    {
        _sequence?.Kill();
    }
    private async UniTask OnNextImgEvent(float time)
    {
        await UniTask.Delay(TimeSpan.FromSeconds(time));
        _emotionIntro.OnImgIntroNext?.Invoke();
    }
}