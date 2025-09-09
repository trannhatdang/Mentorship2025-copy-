using UnityEngine;
using UnityEngine.UI;

public class ChangeCardAmountButton : MonoBehaviour
{
	[SerializeField] bool _isAddition = true;
	[SerializeField] CardBaseEventChannelSO _cardChangeEC;
	[SerializeField] DeckSetupManager _manager;
	private Button _btn;
	private CardBase _card;

	void OnEnable()
	{
		_cardChangeEC.EventChannel += changeCard;
	}

	void OnDisable()
	{
		_cardChangeEC.EventChannel -= changeCard;

	}

	void Start()
	{
		_btn = GetComponent<Button>();
		if(_isAddition)
		{
			_btn.onClick.AddListener(addCard);
		}
		else
		{
			_btn.onClick.AddListener(removeCard);
		}
	}

	void changeCard(CardBase _inCard)
	{
		_card = _inCard;
	}

	void addCard()
	{
		_manager.AddCard(_card);
	}

	void removeCard()
	{
		_manager.RemoveCard(_card);
	}
}
