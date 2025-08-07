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
	[SerializeField] protected EmotionPointSO _stats;
	[SerializeField] HPInforSO _hpInforSO;
	[SerializeField] FPInforSO _fpInforSO;
	[SerializeField] NormalStat _statToShow;
	[SerializeField] TMP_Text _statText;
	private int _stat;

	void Start()
	{
		_stat = (int)GetStat();
	}

	float GetStat()
	{
		switch(_statToShow)
		{
			case NormalStat.HP:
				return _hpInforSO.maxHP;
			case NormalStat.FP:
				return _fpInforSO.maxFP;
			case NormalStat.ATK:
				return _stats.BaseATK;
			case NormalStat.DEF:
				return _stats.BaseDEF;
			case NormalStat.CRIT:
				return _stats.BaseCrit;
			case NormalStat.DODGE:
				return _stats.BaseDodge;
			default:
				Debug.LogWarning("error in Upgradestat");
				return 0;
		}
	}
}
