using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine.UI;

public class ActiveDeckView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField] private GameObject _menuCard;
	[SerializeField] private VoidEventChannelSO _onChangeCardInActiveDeck;
	[SerializeField] private BoolEventChannelSO _onEnterExitCardDeckTab;
	[SerializeField] private VoidEventChannelSO _onDeckChange;

	[SerializeField] private List<MenuCard> _menuCards = new List<MenuCard>();
	
	void OnEnable()
	{
		_onChangeCardInActiveDeck.EventChannel += updatePanel;
		_onDeckChange.EventChannel += updatePanel;
		SceneManager.sceneLoaded += OnSceneLoaded;
		initPanel();
	}
	void OnDisable()
	{
		_onChangeCardInActiveDeck.EventChannel -= updatePanel;
		_onDeckChange.EventChannel -= updatePanel;
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}
	void Start()
	{
	}

	void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		Debug.Log("hi");
		_menuCards.Clear();
		initPanel();
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_onEnterExitCardDeckTab.RaiseEvent(true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_onEnterExitCardDeckTab.RaiseEvent(false);
	}

	void initPanel()
	{
		_menuCards.Clear();
		List<CardBase> _list = DeckManager.Instance.GetActiveDeck();
		foreach(CardBase card in _list)
		{
			GameObject gb = Instantiate(_menuCard, this.transform);
			_menuCards.Add(gb.GetComponent<MenuCard>());
			_menuCards[_menuCards.Count-1].SetParams(card);
		}
	}

	void updateDeck()
	{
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
			Debug.Log(i);
			_menuCards[i].SetParams(card);
			_menuCards[i].gameObject.SetActive(true);
		}

		for(; i < _menuCards.Count; ++i)
		{
			_menuCards[i].gameObject.SetActive(false);
		}

	}
}
