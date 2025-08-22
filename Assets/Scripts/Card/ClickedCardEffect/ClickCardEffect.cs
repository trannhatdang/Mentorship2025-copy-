using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class ClickCardEffect : MonoBehaviour
{
    private ParticleSystem _particle;
    private void Awake() {
        _particle = GetComponent<ParticleSystem>();
    }
    public async void GetEffect(RectTransform startRect, Action callback = null)
    {
        (transform as RectTransform).position = startRect.position;
        transform.SetParent(startRect);
        gameObject.SetActive(true);
        _particle.Play();
        CamShakeEvent.RaiseEvent(0.1f, 0.2f, isShakedUI: true);
        await UniTask.Delay(1000, cancellationToken: this.GetCancellationTokenOnDestroy());
        callback?.Invoke();
    }
}
