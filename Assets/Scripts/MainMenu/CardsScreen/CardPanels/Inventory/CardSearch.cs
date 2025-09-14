using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class CardSearch : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] TMP_InputField _inputField;
    [SerializeField] GameObject _resultCard;

    [Header("Decks")]
    [SerializeField] CombatCardDeckSO _activeDeck;
    [SerializeField] InventorySO _inventory;
    [SerializeField] AllCardsSO _allCards;

    [Header("EventChannels")]
    [SerializeField] BoolEventChannelSO _enterExitCardInventory;

    private List<MenuCard> _cardsDisplaying = new List<MenuCard>();
    void OnEnable()
    {
	_inputField.onValueChanged.AddListener(onValueChange);
    }

    void Start()
    {
	List<CardBase> _inventory = _inventory.GetInventory();
	List<CardBase> _playerInven = _activeDeck.GetCombatCards();
	foreach(CardBase card in _allCards)
	{
		if(_playerInven.Contains(card))
		{
			GameObject gb = Instantiate(_resultCard, transform);
			_cardsDisplaying.Add(gb.GetComponentInChildren<MenuCard>());
			_cardsDisplaying[_cardsDisplaying.Count-1].SetParams(card);
			gb.SetActive(true);

			gb.GetComponentInChildren<TMP_Text>().text = card.name;
		}
	}
    }

    void onValueChange(string input)
    {
	List<CardBase> cardsToDisplay = _allCards.Search(input);

	if(cardsToDisplay == null) return;

	int i = 0;
	for(i = 0; i < cardsToDisplay.Count; ++i)
	{
		_cardsDisplaying[i].SetParams(cardsToDisplay[i]);
		_cardsDisplaying[i].gameObject.transform.parent.GetComponentInChildren<TMP_Text>().text = cardsToDisplay[i].GetCardInf().CardName;
		_cardsDisplaying[i].gameObject.transform.parent.gameObject.SetActive(true);
	}

	for(; i < _cardsDisplaying.Count; ++i)
	{
		_cardsDisplaying[i].gameObject.transform.parent.gameObject.SetActive(false);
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
