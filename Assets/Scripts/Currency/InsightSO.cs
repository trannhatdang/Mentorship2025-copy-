using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;


[CreateAssetMenu(fileName = "InsightSO", menuName = "InsightSO")]
public class InsightSO : ScriptableObject {
	[SerializeField] int _currInsight = 0;
    public int currentInsight
    {
	get 
	{
		return _currInsight;
	}
	set
	{
		OnInsightChange?.Invoke();
		_currInsight = value;
	}
    }
    public int maxInsight = 999999;

    public Action OnInsightChange;
}
