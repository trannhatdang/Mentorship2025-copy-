using System;
using UnityEngine;
using UnityEngine.UI;

public class FPbarUI : MonoBehaviour
{
	[SerializeField] int _FP = 20;
	[SerializeField] int _maxFP;
	[SerializeField] Image _FPbar;
	[SerializeField] IntEventChannelSO OnFPDrain;

	void Start()
	{
		_FP = _maxFP;
	}

	void Update()
	{
		_FP = Math.Clamp(_FP, 0, _maxFP);
		_FPbar.fillAmount = _FP/(_maxFP * 1.0f);
	}

	void OnEnable()
	{
		OnFPDrain.EventChannel += ReduceFP;
	}

	void OnDisable()
	{
		OnFPDrain.EventChannel -= ReduceFP;
	}

	void ReduceFP(int Amount)
	{
		_FP -= Amount;
	}

	void OnGUI()
	{
		if(GUILayout.Button("ReduceFP"))
		{
			ReduceFP(UnityEngine.Random.Range(0, 10));
		}
	}
}
