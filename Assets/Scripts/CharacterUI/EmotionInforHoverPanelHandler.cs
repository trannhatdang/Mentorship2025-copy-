using System;
using TMPro;
using UnityEngine;

public static class EmotionInforHoverEvent
{
    public static Action<EmotionHandler> ActiveEvent;
    public static Action InactiveEvent;
    public static void RaiseActiveEvent(EmotionHandler emotionHandler)
    {
        ActiveEvent?.Invoke(emotionHandler);
    }
    public static void RaiseInactiveEvent()
    {
        InactiveEvent?.Invoke();
    }
}
public class EmotionInforHoverPanelHandler : MonoBehaviour
{
    [Header("Popup")]
    [SerializeField] private RectTransform _infoPopupRect;
    [SerializeField] private TextMeshProUGUI _infoContentTxt;

    [Header("Character Avt Rect")]
    [SerializeField] private RectTransform _playerAvtPosRect;
    [SerializeField] private RectTransform _enemyAvtPosRect;

    private void OnEnable()
    {
        EmotionInforHoverEvent.ActiveEvent += ActiveInfor;
        EmotionInforHoverEvent.InactiveEvent += InactiveInfor;
    }
    private void OnDisable()
    {
        EmotionInforHoverEvent.ActiveEvent -= ActiveInfor;
        EmotionInforHoverEvent.InactiveEvent -= InactiveInfor;
    }
    private void ActiveInfor(EmotionHandler emotionHandler)
    {
        // Set pos.
        _infoPopupRect.position = emotionHandler.GetCharacter() is Player ?
                                _playerAvtPosRect.position : _enemyAvtPosRect.position;

        // Update text.
        switch (emotionHandler.currentEmotion.GetCurrentEmotion())
        {
            case EmotionState.Joy:
                _infoContentTxt.text = EmotionManager.JoyInfoText;
                break;
            case EmotionState.Anger:
                _infoContentTxt.text = EmotionManager.AngerInfoText;
                break;
            case EmotionState.Sorrow:
                _infoContentTxt.text = EmotionManager.SorrowInfoText;
                break;
            case EmotionState.Fear:
                _infoContentTxt.text = EmotionManager.FearInfoText;
                break;
            case EmotionState.Euphoria:
                _infoContentTxt.text = EmotionManager.EuphoriaInfoText;
                break;
            case EmotionState.Rage:
                _infoContentTxt.text = EmotionManager.RageInfoText;
                break;
            case EmotionState.Despair:
                _infoContentTxt.text = EmotionManager.DespairInfoText;
                break;
            case EmotionState.Paranoia:
                _infoContentTxt.text = EmotionManager.ParanoiaInfoText;
                break;
            default:
                _infoContentTxt.text = EmotionManager.NeutralInfoText;
                break;
        }
        Debug.LogError(emotionHandler.GetCharacter() + " " + emotionHandler.currentEmotion.GetCurrentEmotion());
        _infoPopupRect.gameObject.SetActive(true);
    }
    private void InactiveInfor()
    {
        _infoPopupRect.gameObject.SetActive(false);
    }
}
