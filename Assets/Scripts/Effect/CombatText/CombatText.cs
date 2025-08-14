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


        // _rectTransform.DOAnchorPos(startPos + (Vector2)moveOffset, duration)
        //     .SetEase(Ease.OutCubic);

        _content.DOFade(0, duration)
            .SetEase(Ease.InCubic)
            .OnComplete(() =>
            {
                gameObject.SetActive(false);
            });

        _rectTransform.DOAnchorPosY(_rectTransform.localPosition.y + 100f, duration).SetEase(Ease.InOutSine);
        _rectTransform.DOScale(2f, 0.25f).SetEase(Ease.OutBack)
        .OnComplete(()=>
        {
            // _rectTransform.DOAnchorPosY(_rectTransform.localPosition.y + 100f, duration * 0.3f).SetEase(Ease.InOutSine);
            _rectTransform.DOScale(1f, 0.15f).SetEase(Ease.InSine).OnComplete(()=>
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