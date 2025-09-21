using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class CardSearch : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
	[SerializeField] TMP_InputField _inputField;
	[SerializeField] ResultCard _resultCard;

	[Header("Decks")]
	[SerializeField] ActiveMenuDeckSO _activeDeck;
	[SerializeField] InventorySO _inventorySO;
	[SerializeField] AllCardsSO _allCardsSO;

	[Header("EventChannels")]
	[SerializeField] BoolEventChannelSO _enterExitCardInventory;

	private List<ResultCard> _cardsDisplaying = new List<ResultCard>();
	void OnEnable()
	{
		_inputField.onValueChanged.AddListener(onValueChange);
	}

	void Start()
	{
		for(int i = 0; i < CombatCardDeckSO.MaxCardsInDeck; ++i)
		{
			ResultCard rc = Instantiate(_resultCard, transform);
			_cardsDisplaying.Add(rc);
			rc.gameObject.SetActive(false);
		}


		List<CardBase> _inventory = _inventorySO.GetInventory();
		List<CardBase> _allCards = _allCardsSO.GetAllCards();
		for(int i = 0; i < _allCards.Count; ++i)
		{
			if(_inventory.Contains(_allCards[i]))
			{
				_cardsDisplaying[i].SetParams(_allCards[i]);
				_cardsDisplaying[i].gameObject.SetActive(true);
			}
		}
	}

	void onValueChange(string input)
	{
		List<CardBase> cardsToDisplay = _allCardsSO.Search(input);
		List<CardBase> inventory = _inventorySO.GetInventory();

		if(cardsToDisplay == null) return;

		int i = 0;
		for(i = 0; i < cardsToDisplay.Count; ++i)
		{
			if(!inventory.Contains(cardsToDisplay[i]))
			{
				continue;
			}
			_cardsDisplaying[i].SetParams(cardsToDisplay[i]);
			_cardsDisplaying[i].gameObject.GetComponentInChildren<TMP_Text>().text = cardsToDisplay[i].GetCardInfo().cardName;
			_cardsDisplaying[i].gameObject.SetActive(true);
		}

		for(; i < _cardsDisplaying.Count; ++i)
		{
			_cardsDisplaying[i].gameObject.SetActive(false);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_enterExitCardInventory.RaiseEvent(true);
	}
	public void OnPointerExit(PointerEventData eventData)
	{
		_enterExitCardInventory.RaiseEvent(false);
	}
}
