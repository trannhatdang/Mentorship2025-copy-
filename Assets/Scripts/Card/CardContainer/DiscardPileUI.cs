using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class DiscardPileUI : MonoBehaviour, IPointerClickHandler
{
	[SerializeField] GameObject _mainPanel;
	[SerializeField] GameObject _discardPanel;
	[SerializeField] MenuCard _menuCard;
	[SerializeField] CombatCardDeckSO _combatCardDeckSO;
	[SerializeField] DiscardPileSO _discardPileSO;
	[Header("Event Channels")]
	[SerializeField] VoidEventChannelSO _onPlayerBeginTurn;
	[SerializeField] VoidEventChannelSO _onPlayerEndTurn;
	[SerializeField] VoidEventChannelSO _onDiscardPileChange;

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
		_onDiscardPileChange.EventChannel += updateDiscardPanel;
	}

	void OnDisable()
	{
		_onPlayerBeginTurn.EventChannel -= triggerClickable;
		_onPlayerEndTurn.EventChannel -= triggerClickable;
		_onDiscardPileChange.EventChannel -= updateDiscardPanel;
	}
	
	void OnDestroy()
	{
		_discardPileSO.Clear();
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

	public void Add(CardBase card)
	{
		_discardPileSO.Add(card);
		updateDiscardPanel();
	}

	public void Clear()
	{
		_discardPileSO.Clear();
		foreach(var card in _menuCards)
		{
			card.gameObject.SetActive(false);
		}
	}

	public List<CardBase> GetDiscardedCards()
	{
		return _discardPileSO.GetDiscardedCards();
	}

	void triggerClickable()
	{
		_clickable = !_clickable;
	}


	void updateDiscardPanel()
	{
		List<CardBase> _discardedCards = _discardPileSO.GetDiscardedCards();

		int i = 0;
		for(; i < _discardedCards.Count; ++i)
		{
			_menuCards[i].SetParams(_discardedCards[i]);
			_menuCards[i].gameObject.SetActive(true);
		}

		for(; i < _menuCards.Count; ++i)
		{
			_menuCards[i].gameObject.SetActive(false);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		_mainPanel.SetActive(true);
	}
}
