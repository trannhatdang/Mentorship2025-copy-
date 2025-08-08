using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class MainMenu : MonoBehaviour
{
	public static MainMenu instance;
	private Queue<UpgradableStats> _queue = new Queue<UpgradableStats>();
	private List<UpgradableStats> _upgradableStatsList = new List<UpgradableStats>();
	private const uint OFFSTATE = 0b_0000;
	private uint _bits = OFFSTATE;
	[SerializeField] EmotionPointSO _currEmotionPointSO;
	[SerializeField] EmotionPointSO _tempEmotionPointSO;
	[SerializeField] InsightMainMenu _insightDisplay;
	[SerializeField] GameObject _confirmButton;
	[SerializeField] VoidEventChannelSO _onConfirmEventChannelSO;

	void Awake()
	{
		if(instance && instance != this) 
		{
			Destroy(this.gameObject);
		}

		instance = this;
		_tempEmotionPointSO.Copy(_currEmotionPointSO);
	}

	public InsightMainMenu GetInsightDisplay()
	{
		return _insightDisplay;
	}

	public void ConfirmUpgrade()
	{
		_currEmotionPointSO.Copy(_tempEmotionPointSO);
		_insightDisplay.ConfirmInsightValue();
		_confirmButton.SetActive(false);
		_queue.Clear();
		_onConfirmEventChannelSO.RaiseEvent();

	}

	public void RegisterUpgradableStat(UpgradableStats input)
	{
		_upgradableStatsList.Add(input);
	}

	//check bits for confirm button
	void CheckBits()
	{
		if(_bits == OFFSTATE)
		{
			_confirmButton.SetActive(false);
		}
		else
		{
			_confirmButton.SetActive(true);
		}
	}

	public void AddToAdding(UpgradableStats _stats)
	{
		_bits = _bits | (uint)(1 << (int)_stats.StatToUpgrade);
		
		CheckBits();
	}

	public void RemoveFromAdding(UpgradableStats _stats)
	{
		uint mask = (uint)((int)1 << (int)_stats.StatToUpgrade) ^ (uint)0b_1111;

		_bits = _bits & mask;
		CheckBits();
	}
}
