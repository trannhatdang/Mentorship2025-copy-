using System;
using DG.Tweening;
using UnityEngine;
public static class UIShakeEvent
{
    public static Action<float, float> UIShakeAction;
    public static void RaiseEvent(float strength, float duration)
    {
        UIShakeAction?.Invoke(strength, duration);
    }
}
public class ShakeableUI : MonoBehaviour
{
    private void OnEnable()
    {
        UIShakeEvent.UIShakeAction += GetUIShake;
    }
    private void OnDisable()
    {
        UIShakeEvent.UIShakeAction -= GetUIShake;
    }
    private void OnDestroy()
    {
        DOTween.Kill(this);
    }
    private void GetUIShake(float strength, float duration)
    {

        // (transform as RectTransform).DOShakePosition(duration, strength);
        (transform as RectTransform).DOShakeAnchorPos(duration, strength * 100);
        // (transform as RectTransform).DOShakeRotation(duration, strength);
    }
}
