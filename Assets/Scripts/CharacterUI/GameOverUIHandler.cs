using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class GameOverUIHandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] BoolEventChannelSO _gameOver;
    [SerializeField] GameObject _panel;
    [SerializeField] TMP_Text _gameoverTMP;
    [SerializeField] private TextMeshProUGUI _amountInsightPlus;

    [Header("Buttons")]
    [SerializeField] GameObject _retry;
    [SerializeField] GameObject _nextstage;

    [Tooltip("This property is depend on each stage.")]
    [Header("Stage Info")]
    [SerializeField] private StageSlotInfoSO _stageSlotInfoSO;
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
        _panel.transform.DOMoveY(540, 1f);

        if (val)
        {
            _gameoverTMP.text = "YOU WON!";
            _amountInsightPlus.text = "+" + _stageSlotInfoSO.winReceivePoint.ToString();
            // _retry.SetActive(true);
        }
        else
        {
            _gameoverTMP.text = "YOU LOST!";
            _amountInsightPlus.text = "+" + _stageSlotInfoSO.loseReceivePoint.ToString();
            // _retry.SetActive(true);
        }
    }
}
