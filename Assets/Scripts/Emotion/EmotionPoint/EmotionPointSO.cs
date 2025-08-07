using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using System;
[CreateAssetMenu(fileName = "EmotionPointSO", menuName = "EmotionPointSO")]
public class EmotionPointSO : ScriptableObject
{
	[SerializeField]
	int _joyPoint = 1;
	int _angerPoint = 1;
	int _sorrowPoint = 1;
	int _fearPoint = 1;
	float _baseATK = 10f;
	float _baseDEF = 25f;
	float _baseDodge = 20f;
	float _baseCrit = 20f;

	public Action OnChangedValueEvent;

    public int JoyPoint
    {
	    get => _joyPoint;
	    private set 
	    {
		    _joyPoint = value;
		    UpgradeEmotionPoint(EmotionState.Joy);
	    }
    }
    public int AngerPoint
    {
	    get => _angerPoint;
	    private set 
	    {
		    _angerPoint = value;
		    UpgradeEmotionPoint(EmotionState.Anger);
	    }
    }
    public int SorrowPoint
    {
	    get => _sorrowPoint;
	    private set 
	    {
		    _sorrowPoint = value;
		    UpgradeEmotionPoint(EmotionState.Sorrow);
	    }
    }
    public int FearPoint
    {
	    get => _fearPoint;
	    private set 
	    {
		    _fearPoint = value;
		    UpgradeEmotionPoint(EmotionState.Fear);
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

    public void UpgradeEmotionPoint(EmotionState emotion)
    {
        switch (emotion)
        {
            case EmotionState.Joy:
                playerHPInforSO.maxHP += JoyPoint - 1;
                playerFPInforSO.maxFP += JoyPoint / 2;
                break;
            case EmotionState.Sorrow:
                BaseDEF += SorrowPoint - 1;
                break;
            case EmotionState.Anger:
                BaseATK += AngerPoint - 1;
                break;
            case EmotionState.Fear:
                BaseDodge += FearPoint - 1;
                break;
            default:
                break;
        }
    }

    public void AddEmotionPoint(UpgradableStat StatToUpgrade)
    {
	switch(StatToUpgrade)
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
	switch(StatToUpgrade)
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
	if(!other) return;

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

	OnChangedValue();
    }

    void OnChangedValue()
    {
	OnChangedValueEvent?.Invoke();
    }
}
