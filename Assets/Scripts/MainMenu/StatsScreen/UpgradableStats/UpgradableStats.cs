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
		
		MainMenu.instance.RegisterUpgradableStat(this);
		_tempPointsText.text = GetTempStats().ToString();
	}
	void OnEnable()
	{
		_startingValue = GetTempStats();
		_onConfirmEventChannelSO.EventChannel += ChangeStarting;
		_tempStats.OnChangedValueEvent += OnTempStatsChange;
	}

	void OnDisable()
	{
		_onConfirmEventChannelSO.EventChannel -= ChangeStarting;
		_tempStats.OnChangedValueEvent -= OnTempStatsChange;
	}

	public void AddTemp()
	{
		int insightCost = 10 + GetTempStats() * 5;
		if(MainMenu.instance.GetInsightDisplay().ChangeTempInsight(-insightCost))
		{
			_tempStats.AddEmotionPoint(_statToUpgrade);
		}
		CheckIfValueIsStarting();
	}

	public void SubtractTemp()
	{
		int insightCost = 10 + (GetTempStats() - 1) * 5;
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
}
