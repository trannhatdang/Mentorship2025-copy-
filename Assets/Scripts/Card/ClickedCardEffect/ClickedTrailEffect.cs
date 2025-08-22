using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

public class ClickedTrailEffect : MonoBehaviour
{
    [SerializeField] private ParticleSystem _trailParticle;
    [SerializeField] private ParticleSystem _sparkleParticle;
    public void GetEffect(Vector3 startPos, Vector3 endPos, float duration, Action callback = null)
    {
        transform.position = startPos;
        gameObject.SetActive(true);
        _trailParticle.Play();
        transform.DOMove(endPos, duration).OnComplete(async () =>
        {
            _sparkleParticle.Play();
            CamShakeEvent.RaiseEvent(1f, 0.2f, isShakedUI: true);

            await UniTask.Delay(TimeSpan.FromSeconds(_sparkleParticle.main.duration), cancellationToken: this.GetCancellationTokenOnDestroy());
            gameObject.SetActive(false);
            callback?.Invoke();
        });
        
    }
}
