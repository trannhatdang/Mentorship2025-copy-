using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine.UI;

public class CardDeckView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField] private GameObject _menuCard;
	[SerializeField] private VoidEventChannelSO _onChangeCardInActiveDeck;
	[SerializeField] private BoolEventChannelSO _onEnterExitCardDeckTab;

	private List<MenuCard> _menuCards = new List<MenuCard>();
	
	void OnEnable()
	{
		_onChangeCardInActiveDeck.EventChannel += updatePanel;

	}
	void OnDisable()
	{
		_onChangeCardInActiveDeck.EventChannel -= updatePanel;

	}
	void Start()
	{
		initPanel();
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		Debug.Log("etered");
		_onEnterExitCardDeckTab.RaiseEvent(true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		Debug.Log("exietd");
		_onEnterExitCardDeckTab.RaiseEvent(false);
	}

	void initPanel()
	{
		List<CardBase> _list = DeckManager.Instance.GetActiveDeck();
		foreach(CardBase card in _list)
		{
			GameObject gb = Instantiate(_menuCard, this.transform);
			_menuCards.Add(gb.GetComponent<MenuCard>());
			_menuCards[_menuCards.Count-1].SetParams(card.GetCardInfo(), card);
		}
	}

	void updatePanel()
	{
		List<CardBase> _list = DeckManager.Instance.GetActiveDeck();

		int i = 0;
		for(i = 0; i < _list.Count; ++i)
		{
			if(i >= _menuCards.Count)
			{
				GameObject gb = Instantiate(_menuCard, this.transform);
				_menuCards.Add(gb.GetComponent<MenuCard>());
			}

			CardBase card = _list[i];
			_menuCards[i].SetParams(card.GetCardInfo(), card);
			_menuCards[i].gameObject.SetActive(true);
		}

		for(; i < _menuCards.Count; ++i)
		{
			_menuCards[i].gameObject.SetActive(false);
		}

	}
}
