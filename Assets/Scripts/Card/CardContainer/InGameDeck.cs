using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class InGameDeck : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
	[SerializeField] CombatCardDeckSO _deck;
	[SerializeField] Sprite _hover;
	[SerializeField] CardContainer _cardContainer;
	[SerializeField] GameObject _mainPanel;
	[SerializeField] GameObject _deckPanel;
	[SerializeField] GameObject _menuCard;

	[Header("Event Channels")]

	[SerializeField] VoidEventChannelSO _playerBeginTurn;
	[SerializeField] VoidEventChannelSO _playerEndTurn;
	private bool _clickable = false;
	private int _maxNum;
	private List<MenuCard> _menuCards = new List<MenuCard>();
	private Sprite _normal;
	private Image _img;

	void OnEnable()
	{
		_playerBeginTurn.EventChannel += triggerClickable;
		_playerEndTurn.EventChannel += triggerClickable;
	}

	void OnDisable()
	{
		_playerBeginTurn.EventChannel -= triggerClickable;
		_playerEndTurn.EventChannel -= triggerClickable;
	}
	void Start()
	{
		_maxNum = CombatCardDeckSO.MaxCardsInDeck;
		_img = GetComponent<Image>();
		_normal = _img.sprite;

		for(int i = 0; i < _maxNum; ++i)
		{
			_menuCards.Add(Instantiate(_menuCard, _deckPanel.transform).GetComponent<MenuCard>());
			_menuCards[i].gameObject.SetActive(false);
		}
	}


	void triggerClickable()
	{
		_clickable = !_clickable;
	}

	void updatePanel()
	{
		List<CardBase> remcards = _cardContainer.RemainingCardsInDeck;
		for(int i = 0; i < _maxNum; ++i)
		{
			if(i < remcards.Count)
			{
				_menuCards[i].SetParams(remcards[i]);
				Debug.Log(_menuCards[i].Card.GetCardInfo().cardName);
				_menuCards[i].gameObject.SetActive(true);
			}
			else
			{
				_menuCards[i].gameObject.SetActive(false);
			}
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		_mainPanel.SetActive(true);
		updatePanel();
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_img.sprite = _hover;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_img.sprite = _normal;
	}
}
