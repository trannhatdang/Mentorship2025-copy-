using UnityEngine;
using UnityEngine.UI;

public class ChangeActiveDeckCardAmountButton : MonoBehaviour
{
	[SerializeField] bool _isAddition = true;
	[SerializeField] CombatCardDeckSO _activeDeck;
	[Header("EventChannels")]
	[SerializeField] CardBaseEventChannelSO _cardChangeEC;
	[SerializeField] CardBaseEventChannelSO _onCardChangeCount;
	private Button _btn;
	private CardBase _card;

	void Awake()
	{
		_cardChangeEC.EventChannel += changeCard;
	}

	void OnDestroy()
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
		_activeDeck.AddCard(_card);
	}

	void removeCard()
	{
		_activeDeck.AddCard(_card);
	}
}
