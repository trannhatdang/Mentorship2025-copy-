using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using TMPro;

public enum UpgradableStat
{
	JoyPoint,
	SorrowPoint,
	AngerPoint,
	FearPoint
}

public class UpgradableStats : MonoBehaviour
{
	[SerializeField] UpgradableStat _statToUpgrade;
	[SerializeField] TMP_Text _tempPointsText;
	[SerializeField] EmotionPointSO _tempStats;
	[SerializeField] Button _confirmButton;
	[SerializeField] Button _deduceButton;
	[SerializeField] Button _additionButton;

	[SerializeField] VoidEventChannelSO _onConfirmEventChannelSO;
	private int _startingValue;

	public UpgradableStat StatToUpgrade
	{
		get => _statToUpgrade;
		private set => _statToUpgrade = value;
	}

	void Start()
	{
		_startingValue = GetTempStats();
		MainMenu.instance.RegisterUpgradableStat(this);
		_tempPointsText.text = GetTempStats().ToString();
		OnTempStatsChange();
		OnInsightChange();
	}
	void OnEnable()
	{
		_onConfirmEventChannelSO.EventChannel += ChangeStarting;
		_tempStats.OnChangedValueEvent += OnTempStatsChange;
		_tempStats.CurrInsightSO.OnInsightChange += OnInsightChange;
	}

	void OnDisable()
	{
		_onConfirmEventChannelSO.EventChannel -= ChangeStarting;
		_tempStats.OnChangedValueEvent -= OnTempStatsChange;
		_tempStats.CurrInsightSO.OnInsightChange -= OnInsightChange;
	}

	public void AddTemp()
	{
		int insightCost = MainMenu.instance.GetNeededPoints();
		if(MainMenu.instance.GetInsightDisplay().ChangeTempInsight(-insightCost))
		{
			_tempStats.AddEmotionPoint(_statToUpgrade);
		}
		CheckIfValueIsStarting();
	}

	public void SubtractTemp()
	{
		int insightCost = MainMenu.instance.GetBeforeNeededPoints();
		if(GetTempStats() - 1 >= 1 && MainMenu.instance.GetInsightDisplay().ChangeTempInsight(insightCost))
		{
			_tempStats.SubtractEmotionPoint(_statToUpgrade);
		}
		CheckIfValueIsStarting();
	}

	int GetTempStats()
	{
		switch(_statToUpgrade)
		{
			case UpgradableStat.JoyPoint:
				return _tempStats.JoyPoint;
			case UpgradableStat.AngerPoint:
				return _tempStats.AngerPoint;
			case UpgradableStat.SorrowPoint:
				return _tempStats.SorrowPoint;	
			case UpgradableStat.FearPoint:
				return _tempStats.FearPoint;
			default:
				Debug.LogWarning("error in Upgradestat");
				return 0;
		}
	}

	void CheckIfValueIsStarting()
	{
		if(GetTempStats() == _startingValue)
		{
			MainMenu.instance.RemoveFromAdding(this);
		}
		else
		{
			MainMenu.instance.AddToAdding(this);
		}
	}

	void ChangeStarting()
	{
		_startingValue = GetTempStats();
		OnTempStatsChange();
	}

	void OnTempStatsChange()
	{
		_tempPointsText.text = GetTempStats().ToString();
		if(GetTempStats() == _startingValue)
		{
			_deduceButton.gameObject.SetActive(false);
		}
		else
		{
			_deduceButton.gameObject.SetActive(true);
		}
	}

	void OnInsightChange()
	{
		if(MainMenu.instance.GetInsightDisplay().GetCurrentInsight() >= MainMenu.instance.GetNeededPoints())
		{
			_additionButton.gameObject.SetActive(true);
		}
		else
		{
			_additionButton.gameObject.SetActive(false);
		}
	}

}
