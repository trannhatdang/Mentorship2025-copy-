using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class DiscardPile : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField] GameObject _mainPanel;
	[SerializeField] GameObject _discardPanel;
	[SerializeField] MenuCard _menuCard;
	[SerializeField] CombatCardDeckSO _combatCardDeckSO;
	[SerializeField] Sprite _hover;
	[Header("Event Channels")]
	[SerializeField] VoidEventChannelSO _onPlayerBeginTurn;
	[SerializeField] VoidEventChannelSO _onPlayerEndTurn;
	public List<CardBase> CardList 
	{
		get => _cardList;
		set {;}
	}
	private bool _clickable = false;
	private int _maxCards;
	private int _currActiveIndex = 0;
	private Sprite _normal;
	private Image _img;
	private List<CardBase> _cardList = new List<CardBase>();
	private List<MenuCard> _menuCards = new List<MenuCard>();

	void OnEnable()
	{
		_onPlayerBeginTurn.EventChannel += triggerClickable;
		_onPlayerEndTurn.EventChannel += triggerClickable;
	}

	void OnDisable()
	{
		_onPlayerBeginTurn.EventChannel -= triggerClickable;
		_onPlayerEndTurn.EventChannel -= triggerClickable;
	}

	void Start()
	{
		_maxCards = _combatCardDeckSO.GetCombatCards().Count;
		_img = GetComponent<Image>();
		_normal = _img.sprite;

		for(int i = 0; i < _maxCards; ++i)
		{
			_menuCards.Add(Instantiate(_menuCard, _discardPanel.transform).GetComponent<MenuCard>());
			_menuCards[i].gameObject.SetActive(false);
		}
	}

	void triggerClickable()
	{
		_clickable = !_clickable;
	}

	public void Add(CardBase card)
	{
		_cardList.Add(card);
		_menuCards[_currActiveIndex].SetParams(card.GetCardInfo());
		_menuCards[_currActiveIndex++].gameObject.SetActive(true);
	}

	public void Clear()
	{
		foreach(var card in _menuCards)
		{
			card.gameObject.SetActive(false);
		}
		_cardList.Clear();
		_currActiveIndex = 0;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		_mainPanel.SetActive(true);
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
