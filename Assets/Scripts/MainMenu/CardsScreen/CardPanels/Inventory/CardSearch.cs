using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class CardSearch: MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] TMP_InputField _inputField;
    [SerializeField] GameObject _resultCard;
    [SerializeField] BoolEventChannelSO _enterExitCardInventory;
    List<CardBase> _cardsToDisplay = new List<CardBase>();
    List<MenuCard> _cardsDisplaying = new List<MenuCard>();
    void OnEnable()
    {
	_inputField.onValueChanged.AddListener(onValueChange);
    }

    void Start()
    {
	List<CardBase> _allCards = DeckManager.Instance.GetAllCards();
	List<CardBase> _playerInven = DeckManager.Instance.GetPlayerInventory();
	foreach(CardBase card in _allCards)
	{
		if(_playerInven.Contains(card))
		{
			Debug.Log(card.name);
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
	_cardsToDisplay = DeckManager.Instance.Search(input);

	if(_cardsToDisplay == null) return;

	int i = 0;
	for(i = 0; i < _cardsToDisplay.Count; ++i)
	{
		_cardsDisplaying[i].SetParams(_cardsToDisplay[i]);
		_cardsDisplaying[i].gameObject.transform.parent.GetComponentInChildren<TMP_Text>().text = _cardsToDisplay[i].name;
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
