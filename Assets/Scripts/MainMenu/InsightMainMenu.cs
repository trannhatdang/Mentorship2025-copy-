using UnityEngine;
using TMPro;

public class InsightMainMenu : MonoBehaviour
{
	// Start is called once before the first execution of Update after the MonoBehaviour is created
	[SerializeField] InsightSO _currInsightSO;
	[SerializeField] TMP_Text _insightText;
	[SerializeField] int _maxInsight;
	[SerializeField] int _tempInsight;
	private int _startingInsight;
	void Start()
	{
		_tempInsight = _currInsightSO.currentInsight;
		_startingInsight = _tempInsight;
		ChangeText();
	}


	public void ChangeText()
	{
		if (_tempInsight >= MainMenu.instance.GetNeededPoints())
		{
			_insightText.color = Color.white;
		}
		else
		{
			_insightText.color = Color.red;
		}

		_insightText.text = _tempInsight.ToString();
	}

	public bool ChangeTempInsight(int amount)
	{
		if (_tempInsight + amount < 0 || _tempInsight + amount > _currInsightSO.maxInsight)
		{
			return false;
		}
		_tempInsight += amount;
		ChangeText();
		return true;
	}

	public void ConfirmInsightValue()
	{
		_currInsightSO.currentInsight = _tempInsight;
		_startingInsight = _tempInsight;
		ChangeText();
	}

	public int GetCurrentInsight()
	{
		return _tempInsight;
	}
}
