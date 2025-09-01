using UnityEngine;
using UnityEngine.UI;

public class TutorialCard : MonoBehaviour
{
	//executedbeforeothercardsclasses
	public CardBase _cardBase;
	public bool _isExecutable = false;
	private Button _button;
	void Start()
	{
		_cardBase = GetComponent<CardBase>();
		_button = GetComponent<Button>();
		_button.onClick.AddListener(OnMouseDown);
	}
	void OnMouseDown()
	{
		_cardBase.enabled = _isExecutable;
		if(_isExecutable)
		{
			TutorialManager.instance.SendTNCardInterrupt();
		}
		else
		{
			TutorialManager.instance.WrongCardConvo();
		}
	}
} 
