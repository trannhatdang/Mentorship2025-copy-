using DG.Tweening;
using TMPro;
using UnityEngine;

public class TurnCounterUI : MonoBehaviour
{
    // Ref in GameManager.
    [SerializeField] private IntEventChannelSO _onTotalTurnChangeEventSO;
    [SerializeField] private TextMeshProUGUI _turnTxt;
    private void OnEnable() {
        _onTotalTurnChangeEventSO.EventChannel += ChangeTurn;
    }
    private void OnDisable() {
        _onTotalTurnChangeEventSO.EventChannel -= ChangeTurn;
    }
    private void ChangeTurn(int num)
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
