using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using System;
[CreateAssetMenu(fileName = "EmotionPointSO", menuName = "EmotionPointSO")]
public class EmotionPointSO : ScriptableObject
{
	[Header("Emotion Point")]
	[SerializeField] int _joyPoint = 1;
	[SerializeField] int _angerPoint = 1;
	[SerializeField] int _sorrowPoint = 1;
	[SerializeField] int _fearPoint = 1;

	[Header("CharStat")]
	[SerializeField] float _baseATK = 25f;
	[SerializeField] float _baseDEF = 20f;
	[SerializeField] float _baseDodge = 10f;
	[SerializeField] float _baseCrit = 15f;

	[Header("Insight")]
	[SerializeField] private InsightSO _insightSO;
	public Action OnChangedValueEvent;

	public int JoyPoint
	{
		get => _joyPoint;
		private set
		{
			if (value <= 0) return;
			int before = _joyPoint;
			_joyPoint = value;
			if (before < _joyPoint)
			{
				UpgradeEmotionPoint(EmotionState.Joy);
			}
			else if (before > _joyPoint)
			{
				DowngradeEmotionPoint(EmotionState.Joy);
			}
		}
	}
	public int AngerPoint
	{
		get => _angerPoint;
		private set
		{
			if (value <= 0) return;
			int before = _angerPoint;
			_angerPoint = value;
			if (before < _angerPoint)
			{
				UpgradeEmotionPoint(EmotionState.Anger);
			}
			else if (before > _angerPoint)
			{
				DowngradeEmotionPoint(EmotionState.Anger);
			}
		}
	}
	public int SorrowPoint
	{
		get => _sorrowPoint;
		private set
		{
			if (value <= 0) return;
			int before = _sorrowPoint;
			_sorrowPoint = value;
			if (before < _sorrowPoint)
			{
				UpgradeEmotionPoint(EmotionState.Sorrow);
			}
			else if (before > _sorrowPoint)
			{
				DowngradeEmotionPoint(EmotionState.Sorrow);
			}
		}
	}
	public int FearPoint
	{
		get => _fearPoint;
		private set
		{
			if (value <= 0) return;
			int before = _fearPoint;
			_fearPoint = value;
			if (before < _fearPoint)
			{
				UpgradeEmotionPoint(EmotionState.Fear);
			}
			else if (before > _fearPoint)
			{
				DowngradeEmotionPoint(EmotionState.Fear);
			}
		}
	}

	public HPInforSO playerHPInforSO;
	public FPInforSO playerFPInforSO;

	public float BaseATK
	{
		get => _baseATK;
		private set
		{
			_baseATK = value;
			OnChangedValue();
		}
	}
	public float BaseDEF
	{
		get => _baseDEF;
		private set
		{
			_baseDEF = value;
			OnChangedValue();
		}
	}
	public float BaseDodge
	{
		get => _baseDodge;
		private set
		{
			_baseDodge = value;
			OnChangedValue();
		}
	}
	public float BaseCrit
	{
		get => _baseCrit;
		private set
		{
			_baseCrit = value;
			OnChangedValue();
		}
	}

	public int CurrLevel
	{
		get
		{
			int ans = JoyPoint + SorrowPoint + AngerPoint + FearPoint;
			if(ans >= 0)
			{
				return (int)ans;
			}
			else return 0;
		}
		private set 
		{
			;
		}
	}

	public InsightSO CurrInsightSO
	{
		get
		{
			return _insightSO;
		}
		private set => _insightSO = value;
	}

	void Awake()
	{
		OnChangedValue();
	}

	public void UpgradeEmotionPoint(EmotionState emotion)
	{
		switch (emotion)
		{
			case EmotionState.Joy:
				playerHPInforSO.maxHP += JoyPoint - 1;
				playerFPInforSO.maxFP += JoyPoint / 2;
				OnChangedValue();
				break;
			case EmotionState.Sorrow:
				BaseDEF += SorrowPoint - 1;
				break;
			case EmotionState.Anger:
				BaseATK += AngerPoint - 1;
				BaseCrit += AngerPoint * 0.2f;
				break;
			case EmotionState.Fear:
				BaseDodge += FearPoint * 0.2f;
				break;
			default:
				break;
		}
	}
	public void DowngradeEmotionPoint(EmotionState emotion)
	{
		switch (emotion)
		{
			case EmotionState.Joy:
				playerHPInforSO.maxHP -= JoyPoint;
				playerFPInforSO.maxFP -= (JoyPoint + 1) / 2;
				OnChangedValue();
				break;
			case EmotionState.Sorrow:
				BaseDEF -= SorrowPoint;
				break;
			case EmotionState.Anger:
				BaseATK -= AngerPoint;
				BaseCrit -= (AngerPoint + 1) * 0.2f;
				break;
			case EmotionState.Fear:
				BaseDodge -= (FearPoint + 1) * 0.2f;
				break;
			default:
				break;
		}
	}

	public void AddEmotionPoint(UpgradableStat StatToUpgrade)
	{
		switch (StatToUpgrade)
		{
			case UpgradableStat.JoyPoint:
				JoyPoint++;
				break;
			case UpgradableStat.AngerPoint:
				AngerPoint++;
				break;
			case UpgradableStat.SorrowPoint:
				SorrowPoint++;
				break;
			case UpgradableStat.FearPoint:
				FearPoint++;
				break;
			default:
				Debug.LogWarning("error in Upgradestat");
				break;
		}
	}

	public void SubtractEmotionPoint(UpgradableStat StatToUpgrade)
	{
		switch (StatToUpgrade)
		{
			case UpgradableStat.JoyPoint:
				JoyPoint--;
				break;
			case UpgradableStat.AngerPoint:
				AngerPoint--;
				break;
			case UpgradableStat.SorrowPoint:
				SorrowPoint--;
				break;
			case UpgradableStat.FearPoint:
				FearPoint--;
				break;
			default:
				Debug.LogWarning("error in Upgradestat");
				break;
		}
	}

	public void Copy(EmotionPointSO other)
	{
		if (!other) return;

		this._joyPoint = other.JoyPoint;
		this._sorrowPoint = other.SorrowPoint;
		this._angerPoint = other.AngerPoint;
		this._fearPoint = other.FearPoint;

		this.playerHPInforSO.maxHP = other.playerHPInforSO.maxHP;
		this.playerFPInforSO.maxFP = other.playerFPInforSO.maxFP;

		this._baseATK = other.BaseATK;
		this._baseDEF = other.BaseDEF;
		this._baseCrit = other.BaseCrit;
		this._baseDodge = other.BaseDodge;
	}

	//this is stupid
	public void InvokeOnChangedValue()
	{
		OnChangedValue();
	}

	void OnChangedValue()
	{
		OnChangedValueEvent?.Invoke();
		_insightSO.OnInsightChange?.Invoke();
	}
}
