using UnityEngine;
using System.Collections.Generic;

public class MainMenu : MonoBehaviour
{
	public static MainMenu instance;
	private List<UpgradableStats> _upgradableStatsList = new List<UpgradableStats>();
	[SerializeField] InsightSO _currInsight;
	[SerializeField] EmotionPointSO _currEmotionPointSO;
	[SerializeField] EmotionPointSO _tempEmotionPointSO;
	
	public EmotionPointSO PlayerStats
	{
		get => _currEmotionPointSO;
		private set => _currEmotionPointSO = value;
	}
	public EmotionPointSO TempPlayerStats
	{
		get => _tempEmotionPointSO;
		private set => _tempEmotionPointSO = value;
	}

	void Awake()
	{
		if(instance && instance != this) 
		{
			Destroy(this.gameObject);
		}

		instance = this;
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
