using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
public static class ComboCardEvent
{
    public static Action<int> EventChannel;
    public static void RaiseEvent(int arg)
    {
        EventChannel?.Invoke(arg);
    }
}
public class ComboCardTextHandler : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _comboCardTxt;
    [SerializeField] private RectTransform _startPosRect;
    // private bool _isNextCombo = true;

    private void Awake()
    {
        _comboCardTxt.rectTransform.position = _startPosRect.position;
    }
    private void Start() {
        _comboCardTxt.gameObject.SetActive(false);
    }
    private void OnEnable()
    {
        ComboCardEvent.EventChannel += DisplayComboCardText;
    }
    private void OnDisable() {
        ComboCardEvent.EventChannel -= DisplayComboCardText;
    }
    private void DisplayComboCardText(int num)
    {
        DOTween.Kill(_comboCardTxt);
        _comboCardTxt.gameObject.SetActive(true);

        // Init pos.
        _comboCardTxt.rectTransform.position = _startPosRect.position;

        // Set combo text.
        if(num == 2 || num == 3) _comboCardTxt.text = "COMBO X" + num.ToString() + " CARDS";

        // Anim effect.
        Sequence seq = DOTween.Sequence();
        seq.Append(_comboCardTxt.rectTransform.DOAnchorPos(Vector2.zero, 0.2f).SetEase(Ease.InOutQuad))
        .AppendInterval(9)
        .Append(_comboCardTxt.rectTransform.DOAnchorPos(_startPosRect.anchoredPosition, 0.2f).SetEase(Ease.InOutSine))
        .OnComplete(()=>_comboCardTxt.gameObject.SetActive(false));
    }
}
