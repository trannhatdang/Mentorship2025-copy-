using UnityEngine;
using UnityEngine.UI;

public class ChangeCardAmount : MonoBehaviour
{
	[SerializeField] bool _isAddition = true;
	[SerializeField] CombatCardDeckSO _combatCardDeck;
	[SerializeField] TotalCardDeckSO _totalCardDeck;
	[SerializeField] CardBase _card;
	private Button _btn;

	void Start()
	{
		_btn = GetComponent<Button>();
		// _card = 
		if(_isAddition)
		{
			_btn.onClick.AddListener(Add);
		}
		else
		{
			_btn.onClick.AddListener(Subtract);
		}
	}


	void Add()
	{
		// int currAmount = _combatCardDeck.GetCardAmount(_card);


	}

	void Subtract()
	{

	}
}
