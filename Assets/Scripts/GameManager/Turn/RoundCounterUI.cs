using DG.Tweening;
using TMPro;
using UnityEngine;

public class RoundCounterUI : MonoBehaviour
{
    // Ref in GameManager.
    [SerializeField] private IntEventChannelSO _onRoundChangeEventSO;
    [SerializeField] private TextMeshProUGUI _turnTxt;
    private void OnEnable() {
        _onRoundChangeEventSO.EventChannel += ChangeRound;
    }
    private void OnDisable() {
        _onRoundChangeEventSO.EventChannel -= ChangeRound;
    }
    private void ChangeRound(int num)
    {
        _turnTxt.text = num.ToString();
        Vector3 _extraScaleOut = Vector3.one * 2;

        float duration = 0.25f;

        _turnTxt.rectTransform.DOScale(_turnTxt.rectTransform.localScale + _extraScaleOut, duration).SetEase(Ease.InOutSine)
        .OnComplete(() =>
        {
            _turnTxt.rectTransform.DOScale(_turnTxt.rectTransform.localScale - _extraScaleOut, duration).SetEase(Ease.InOutSine);
        });

        _turnTxt.rectTransform.DOShakeRotation(2 * duration, strength: new Vector3(0, 0, 10), vibrato: 10);

    }
}
