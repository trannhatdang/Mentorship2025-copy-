using UnityEngine;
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

	void Start()
	{
		MainMenu.instance.RegisterUpgradableStat(this);
		_tempPointsText.text = GetTempStat().ToString();
	}
	void OnEnable()
	{
		_tempStats.OnChangedValueEvent += OnTempStatChange;
	}

	void OnDisable()
	{
		_tempStats.OnChangedValueEvent -= OnTempStatChange;
	}

	public void AddTemp()
	{
		_tempStats.AddEmotionPoint(_statToUpgrade);
	}

	public void SubtractTemp()
	{
		_tempStats.SubtractEmotionPoint(_statToUpgrade);
	}

	int GetTempStat()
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

	void OnTempStatChange()
	{
		_tempPointsText.text = GetTempStat().ToString();
	}
}
