using CustomObjectPool;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class CombatText : MonoBehaviour
{
    private TextMeshProUGUI _content;
    private RectTransform _rectTransform;

    private void Awake()
    {
        _content = GetComponent<TextMeshProUGUI>();
        _rectTransform = GetComponent<RectTransform>();
    }

    private void OnDisable()
    {

        DOTween.Kill(_rectTransform);
        DOTween.Kill(_content);

        // ObjectPoolManager.ReturnToPool<CombatTextManager, CombatText>(this);
    }


    public void GetEffect(string content, Vector2 startPos, Vector3 moveOffset, float duration)
    {
        _content.text = content;
        _content.alpha = 1f;

        GetAnim(startPos, moveOffset, duration);
    }

    private void GetAnim(Vector2 startPos, Vector3 moveOffset, float duration)
    {

        _rectTransform.anchoredPosition = startPos;


        _rectTransform.DOAnchorPos(startPos + (Vector2)moveOffset, duration)
            .SetEase(Ease.OutCubic);


        _content.DOFade(0, duration)
            .SetEase(Ease.InCubic)
            .OnComplete(() =>
            {
                gameObject.SetActive(false);
            });


        // Sequence scaleSequence = DOTween.Sequence();
        // scaleSequence.Append(_rectTransform.DOScale(1.5f, duration * 0.5f).SetEase(Ease.OutBack));
        // scaleSequence.Append(_rectTransform.DOScale(1f, duration * 0.5f).SetEase(Ease.InSine));
        // scaleSequence.Join(_rectTransform.DOAnchorPosY(_rectTransform.localPosition.y + 50f, duration * 0.5f).SetEase(Ease.InOutSine));

        _rectTransform.DOScale(1.3f, duration * 0.7f).SetEase(Ease.OutBack)
        .OnComplete(()=>
        {
            _rectTransform.DOAnchorPosY(_rectTransform.localPosition.y + 100f, duration * 0.3f).SetEase(Ease.InOutSine);
            _rectTransform.DOScale(1f, duration * 0.15f).SetEase(Ease.InSine).SetDelay(duration * 0.15f).OnComplete(()=>
            {
                // ObjectPoolManager.ReturnToPool<CombatTextManager, CombatText>(this);
            });
        });

    }
    public void SetColor(Color color)
    {
        _content.color = color;
    }
}