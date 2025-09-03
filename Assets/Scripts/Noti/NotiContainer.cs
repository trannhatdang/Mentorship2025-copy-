using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NotiContainer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _notiText;
    [SerializeField] private Image _notiImage;
    private float _duration = 1.5f;
    public void Display(string content)
    {
        _notiText.text = content;
        _notiImage.DOFade(0, 0.01f);
        gameObject.SetActive(true);

        Sequence seq = DOTween.Sequence();
        seq.Append(_notiImage.DOFade(1, _duration * 0.15f).SetEase(Ease.InOutSine))
        .AppendInterval(_duration * 0.7f)
        .Append(_notiImage.DOFade(0, _duration * 0.15f).SetEase(Ease.InOutSine))
        .OnComplete(() => gameObject.SetActive(false));
    }
}
