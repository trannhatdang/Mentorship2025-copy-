using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class GameOverUIHandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private string[] _lossTipsArr =
        {"You only attack when switching to Anger, maybe try less Anger cards?",
         "Your FP is very important, preserve it!",
         "Try upgrading your stats or get new cards.",
         "Study your enemies skills and find a strategy."};
    [SerializeField] BoolEventChannelSO _gameOver;
    [SerializeField] GameObject _panel;
    [SerializeField] TMP_Text _gameoverTMP;
    [SerializeField] TextMeshProUGUI _amountInsightPlus;
    [SerializeField] TextMeshProUGUI _lossTips;
    [SerializeField] private RectTransform _viewPosRect;

    [Header("Buttons")]
    [SerializeField] GameObject _retry;
    [SerializeField] GameObject _nextstage;

    [Tooltip("This property is depend on each stage.")]
    [Header("Stage Info")]
    [SerializeField] private StageSlotInfoSO _stageSlotInfoSO;

    [Header("Audio")]
    [SerializeField] private AudioClipSO _winAudioClipSO;
    [SerializeField] private AudioClipSO _loseAudioClipSO;
    [SerializeField] private PlayAudioEventSO _playAudioEventSO;
    void OnEnable()
    {
        _gameOver.EventChannel += OpenPanel;
    }

    void OnDisable()
    {
        _gameOver.EventChannel -= OpenPanel;
    }

    void OpenPanel(bool val)
    {
        (_panel.transform as RectTransform).DOAnchorPos(_viewPosRect.anchoredPosition, 1f).SetEase(Ease.InOutQuad);

        if (val)
        {
            _gameoverTMP.text = "YOU WON!";
            _amountInsightPlus.text = "+" + _stageSlotInfoSO.winReceivePoint.ToString();
            _lossTips.gameObject.SetActive(false);
            // _retry.SetActive(true);
            _playAudioEventSO.RaiseEvent(_winAudioClipSO);
        }
        else
        {
            _gameoverTMP.text = "YOU LOST!";
            _amountInsightPlus.text = "+" + _stageSlotInfoSO.loseReceivePoint.ToString();
            _lossTips.gameObject.SetActive(true);
            _lossTips.text = _lossTipsArr[Random.Range(0, _lossTipsArr.Length)];
            // _retry.SetActive(true);
            _playAudioEventSO.RaiseEvent(_loseAudioClipSO);
        }
    }
}
