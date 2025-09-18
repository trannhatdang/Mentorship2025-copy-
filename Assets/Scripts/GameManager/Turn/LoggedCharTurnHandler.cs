using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public static class LoggedCharTurnEvent
{
    public static Action<CharacterBase> LoggedTurnEvent;
    public static void RaiseEvent(CharacterBase character)
    {
        LoggedTurnEvent?.Invoke(character);
    }
}
public class LoggedCharTurnHandler : MonoBehaviour
{
    [SerializeField] private Image _container;
    [SerializeField] private TextMeshProUGUI _contentTxt;
    private float _scaleDuration = 0.25f;
    private float _interval = 0.5f;
    private void OnEnable() {
        LoggedCharTurnEvent.LoggedTurnEvent += LogCharTurnUI;
    }
    private void OnDisable()
    {
        LoggedCharTurnEvent.LoggedTurnEvent -= LogCharTurnUI;
    }
    private void Start() {
        _container.gameObject.SetActive(false);
    }
    private void LogCharTurnUI(CharacterBase character)
    {
        if (character is Player)
        {
            _contentTxt.text = "PLAYER'S TURN";
        }
        else
        {
            _contentTxt.text = "ENEMY'S TURN";
        }

        _container.gameObject.SetActive(true);

        Sequence seq = DOTween.Sequence();
        seq.Append(_container.rectTransform.DOScaleY(1f, _scaleDuration))
        .AppendInterval(_interval)
        .Append(_container.rectTransform.DOScaleY(0f, _scaleDuration))
        .OnComplete(() => _container.gameObject.SetActive(false));
    }
}
