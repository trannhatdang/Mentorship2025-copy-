using DG.Tweening;
using UnityEngine;

public class RewardContent : MonoBehaviour
{
    private float _duration = 0.25f;
    private void Awake()
    {
        gameObject.SetActive(false);
    }


    public void ShowRewardContent(bool val = true)
    {
        Sequence seq = DOTween.Sequence();
        Vector3 offset = Vector3.one;
        if (val)
        {
            gameObject.SetActive(true);
            seq.Append((transform as RectTransform).DOScale(offset * 0.01f, 0.01f))
            // .AppendCallback(() => gameObject.SetActive(true))
            .Append((transform as RectTransform).DOScale(offset * 1.5f, _duration).SetEase(Ease.InOutQuad))
            .Append((transform as RectTransform).DOShakeScale(0.1f, strength: 0.5f))
            .Append((transform as RectTransform).DOScale(offset, 0.1f).SetEase(Ease.InOutSine));
        }
        else
        {
            seq.Append((transform as RectTransform).DOScale(offset * 0, _duration).SetEase(Ease.InOutQuad))
            .AppendCallback(() => gameObject.SetActive(false));
        }
    }
}
