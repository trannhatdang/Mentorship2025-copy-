using UnityEngine;
using System.Collections.Generic;
using TMPro;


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

	void OnGUI()
	{
		if(GUILayout.Button("reset"))
		{
			ChangeText();
		}
	}

	void Start()
	{
		_statText.text = GetStat().ToString();
		_tempStatText.text = GetTempStat().ToString();
	}

	void OnEnable()
	{
		_tempStats.OnChangedValueEvent += ChangeTempText;
		_stats.OnChangedValueEvent += ChangeText;
	}
	void OnDisable()
	{
		_tempStats.OnChangedValueEvent -= ChangeTempText;
		_stats.OnChangedValueEvent -= ChangeText;
	}

	float GetTempStat()
	{
		switch(_statToShow)
		{
			case NormalStat.HP:
				return _tempStats.playerHPInforSO.maxHP;
			case NormalStat.FP:
				return _tempStats.playerFPInforSO.maxFP;
			case NormalStat.ATK:
				return _tempStats.BaseATK;
			case NormalStat.DEF:
				return _tempStats.BaseDEF;
			case NormalStat.CRIT:
				return _tempStats.BaseCrit;
			case NormalStat.DODGE:
				return _tempStats.BaseDodge;
			default:
				Debug.LogWarning("error in normalstat");
				return 0;
		}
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
		_tempStatText.text = GetTempStat().ToString();
	}
	void ChangeText()
	{
		_statText.text = GetStat().ToString();
	}
}
