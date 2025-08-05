using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class PassiveText : MonoBehaviour
{
	[SerializeField] private TMP_Text _mainTMP;
	[SerializeField] private string _textbefore;
	[SerializeField] private string _textafter;
	private int _counter = 0;
	[SerializeField] bool _useCounter;

	public void ResetCounter()
	{
		if(!_useCounter) return;
		_counter = 0;
		_mainTMP.text = _textbefore + _counter.ToString() + _textafter;
	}

	public void SetCounter(int val)
	{
		if(!_useCounter) return;
		_counter = val;
		_mainTMP.text = _textbefore + _counter.ToString() + _textafter;
	}
}
