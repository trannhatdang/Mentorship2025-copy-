using System;
using DG.Tweening;
using UnityEngine;
public static class CamShakeEvent
{
    public static Action<float, float, bool> CamShakeAction;
    public static void RaiseEvent(float strength, float duration, bool isShakedUI = false)
    {
        CamShakeAction?.Invoke(strength, duration, isShakedUI);
    }
}
public class CamShake : MonoBehaviour
{
    bool isShaked = false;
    private void OnEnable()
    {
        CamShakeEvent.CamShakeAction += GetCamShake;
    }
    private void OnDisable()
    {
        CamShakeEvent.CamShakeAction -= GetCamShake;
    }
    private void OnDestroy() {
        DOTween.Kill(this);
    }
    private void GetCamShake(float strength, float duration, bool isShakedUI = false)
    {
        if (isShaked) return;
        isShaked = true;
        if (isShakedUI)
        {
            UIShakeEvent.RaiseEvent(strength, duration);
        }
        transform.DOShakePosition(duration, strength);
        transform.DOShakeRotation(duration, strength).OnComplete(() => isShaked = false);
        
    }
}