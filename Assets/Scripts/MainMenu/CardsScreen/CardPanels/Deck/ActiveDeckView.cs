using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine.UI;

public class ActiveDeckView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField] CombatCardDeckSO _activeDeck;
	[SerializeField] private GameObject _menuCard;
	[SerializeField] private VoidEventChannelSO _onChangeCardInActiveDeck;
	[SerializeField] private BoolEventChannelSO _onEnterExitCardDeckTab;

	private List<MenuCard> _menuCards = new List<MenuCard>();
	void Start()
	{
		initPanel();
	}

	void OnEnable()
	{
		_onChangeCardInActiveDeck.EventChannel += updatePanel;
	}
	void OnDisable()
	{
		_onChangeCardInActiveDeck.EventChannel -= updatePanel;
	}

	void initPanel()
	{
		_menuCards.Clear();
		List<CardBase> _deck = _activeDeck.GetCombatCards();
		for(int i = 0; i < _activeDeck.MaxCardsInDeck; ++i)
		{
			GameObject gb = Instantiate(_menuCard, this.transform);
			_menuCards.Add(gb.GetComponent<MenuCard>());
			gb.SetActive(false);
		}

		for(int i = 0; i < _list.Count; ++i)
		{
			_menuCards[i].SetParams(card);
			_menuCards[i].gameObject.SetActive(true);
		}
	}

	void updatePanel()
	{
		List<CardBase> _deck = _activeDeck.GetCombatCards();

		int i = 0;
		for(i = 0; i < _deck.Count; ++i)
		{
			_menuCards[i].SetParams(card);
			_menuCards[i].gameObject.SetActive(true);
		}

		for(; i < _menuCards.Count; ++i)
		{
			_menuCards[i].gameObject.SetActive(false);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_onEnterExitCardDeckTab.RaiseEvent(true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_onEnterExitCardDeckTab.RaiseEvent(false);
	}
}
