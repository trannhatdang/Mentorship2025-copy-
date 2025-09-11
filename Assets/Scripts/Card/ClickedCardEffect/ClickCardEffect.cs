using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class ClickCardEffect : MonoBehaviour
{
    private Image _img;
    private float _duration = 0.25f;
    private void Awake()
    {
        _img = GetComponent<Image>();
    }
    private void OnEnable()
    {

    }
    public async void GetEffect(RectTransform startRect, Action callback = null)
    {
        try
        {
            (transform as RectTransform).position = startRect.position;
            transform.SetParent(startRect);
            gameObject.SetActive(true);
            Sequence seq = DOTween.Sequence();
            seq.Append(_img.DOFade(0f, 0.01f))
            .Append(_img.DOFade(1, _duration * 0.3f).SetEase(Ease.InQuad))
            .Append(_img.DOFade(0f, _duration * 0.7f).SetEase(Ease.OutQuad));

            startRect.DOShakeRotation(_duration, strength: new Vector3(0f, 0f, 10f));
            startRect.DOShakeAnchorPos(_duration);

            CamShakeEvent.RaiseEvent(0.2f, 0.2f, isShakedUI: true);

            await UniTask.Delay(TimeSpan.FromSeconds(_duration), cancellationToken: this.GetCancellationTokenOnDestroy());
            callback?.Invoke();
        }
        catch (OperationCanceledException) { }

    }
}
