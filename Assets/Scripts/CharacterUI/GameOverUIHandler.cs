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

	if(val)
	{
		_gameoverTMP.text = "YOU WON!";
        _amountInsightPlus.text = "+100";
		_retry.SetActive(true);
	}
	else
	{
		_gameoverTMP.text = "YOU LOST!";
        _amountInsightPlus.text = "+10";
		_retry.SetActive(true);
	}
    }
}
