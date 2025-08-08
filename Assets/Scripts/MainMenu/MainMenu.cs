using UnityEngine;
using System.Collections.Generic;

public class MainMenu : MonoBehaviour
{
	public static MainMenu instance;
	private List<UpgradableStats> _upgradableStatsList = new List<UpgradableStats>();
	[SerializeField] InsightSO _currInsight;
	[SerializeField] EmotionPointSO _currEmotionPointSO;
	[SerializeField] EmotionPointSO _tempEmotionPointSO;

	void Awake()
	{
		if(instance && instance != this) 
		{
			Destroy(this.gameObject);
		}

		instance = this;
		_tempEmotionPointSO.Copy(_currEmotionPointSO);
	}

	public void ConfirmUpgrade()
	{
		_currEmotionPointSO.Copy(_tempEmotionPointSO);
	}

	public void RegisterUpgradableStat(UpgradableStats input)
	{
		_upgradableStatsList.Add(input);
	}
}
