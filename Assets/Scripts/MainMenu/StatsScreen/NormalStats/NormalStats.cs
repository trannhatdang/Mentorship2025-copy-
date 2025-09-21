using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System;


enum NormalStat
{
	HP,
	FP,
	ATK,
	DEF,
	CRIT,
	DODGE
}

public class NormalStats : MonoBehaviour
{
	[SerializeField] NormalStat _statToShow;
	[SerializeField] TMP_Text _tempStatText;
	[SerializeField] TMP_Text _statText;
	[SerializeField] EmotionPointSO _tempStats;
	[SerializeField] EmotionPointSO _stats;

	void Start()
	{
		_statText.text = GetStat().ToString();
		_tempStatText.text = GetTempStat().ToString();
	}

	void OnEnable()
	{
		_tempStats.OnChangedValueEvent += ChangeTempText;
		_stats.OnChangedValueEvent += ChangeText;
		_stats.OnChangedValueEvent += ChangeTempText;
	}
	void OnDisable()
	{
		_tempStats.OnChangedValueEvent -= ChangeTempText;
		_stats.OnChangedValueEvent -= ChangeText;
		_stats.OnChangedValueEvent -= ChangeTempText;
	}

	float GetTempStat()
	{
		float TempStat = 0; 
		switch(_statToShow)
		{
			case NormalStat.HP:
				TempStat = _tempStats.playerHPInforSO.maxHP;
				break;
			case NormalStat.FP:
				TempStat = _tempStats.playerFPInforSO.maxFP;
				break;
			case NormalStat.ATK:
				TempStat = _tempStats.BaseATK;
				break;
			case NormalStat.DEF:
				TempStat = _tempStats.BaseDEF;
				break;
			case NormalStat.CRIT:
				TempStat = _tempStats.BaseCrit;
				break;
			case NormalStat.DODGE:
				TempStat = _tempStats.BaseDodge;
				break;
			default:
				Debug.LogWarning("error in normalstat");
				return 0;
		}
		return TempStat;
	}

	float GetStat()
	{
		switch(_statToShow)
		{
			case NormalStat.HP:
				return _stats.playerHPInforSO.maxHP;
			case NormalStat.FP:
				return _stats.playerFPInforSO.maxFP;
			case NormalStat.ATK:
				return _stats.BaseATK;
			case NormalStat.DEF:
				return _stats.BaseDEF;
			case NormalStat.CRIT:
				return _stats.BaseCrit;
			case NormalStat.DODGE:
				return _stats.BaseDodge;
			default:
				Debug.LogWarning("error in normalstat");
				return 0;
		}
	}

	void ChangeTempText()
	{
		float TempStat = GetTempStat();
		string ans = TempStat.ToString();
		if(TempStat > GetStat())
		{
			ans = ans + " (" + (Math.Round((double)TempStat - GetStat(),1)).ToString() + ")";
		}

		_tempStatText.text = ans;
	}
	void ChangeText()
	{
		_statText.text = GetStat().ToString();
	}
}
