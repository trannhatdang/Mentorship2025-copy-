using System;
using UnityEngine;
using UnityEngine.UI;

public class FPbarUI : MonoBehaviour
{
	private int _FP;
	[SerializeField] int _maxFP;
	[SerializeField] Image _FPbar;
	[SerializeField] IntEventChannelSO OnFPDrain;

	void Update()
	{
		_FP = Math.Clamp(_FP, 0, _maxFP);
		_FPbar.fillAmount = _FP;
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
