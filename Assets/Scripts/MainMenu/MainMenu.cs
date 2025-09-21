using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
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

	[Header("Event Channel")]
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

    private int CalculateCostForLevel(int level)
    {
        if (level < 4) return 100; // Base cost before the formula gets weird
        return 100 + (level - 4) + (int)(Mathf.Pow(2, level - 4) - 1);
    }


	//register stuff
    public void RegisterUpgradableStat(UpgradableStats input)
    {
        _upgradableStatsList.Add(input);
    }

	//NeededPointsStuff
	public int GetNeededPoints()
	{
		// Cost to go from the current level to the next
		return CalculateCostForLevel(_tempEmotionPointSO.CurrLevel);
	}

	public int GetBeforeNeededPoints()
	{
		// The cost that was paid to reach the current level
		// (i.e., the cost to go from the previous level to this one)
		return CalculateCostForLevel(_tempEmotionPointSO.CurrLevel - 1);
	}

	//confirmupgrade
	public void ConfirmUpgrade()
	{
		_currEmotionPointSO.Copy(_tempEmotionPointSO);
		_currEmotionPointSO.InvokeOnChangedValue();
		_insightDisplay.ConfirmInsightValue();
		_confirmButton.SetActive(false);
		_queue.Clear();
		_onConfirmEventChannelSO.RaiseEvent();
		_insightDisplay.ChangeText();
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

	//get functions
	public InsightMainMenu GetInsightDisplay()
	{
		return _insightDisplay;
	}

}
