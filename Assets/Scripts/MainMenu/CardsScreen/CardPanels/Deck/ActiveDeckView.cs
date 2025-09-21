using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine.UI;

public class ActiveDeckView : MonoBehaviour
{
	[SerializeField] ActiveMenuDeckSO _activeMenuDeck;
	[SerializeField] DeckProfilesSO _deckProfiles;
	[SerializeField] private GameObject _menuCard;
	[Header("EventChannels")]
	[SerializeField] private VoidEventChannelSO _onRefDeckChanged;

	private List<MenuCard> _menuCards = new List<MenuCard>();
	private bool _initialized = false;
	void Start()
	{
		_initialized = false;
		initPanel();
	}

	void OnEnable()
	{
		_onRefDeckChanged.EventChannel += updatePanel;
		reopenPanel();
	}
	void OnDisable()
	{
		_onRefDeckChanged.EventChannel -= updatePanel;
	}

	void reopenPanel()
	{
		if(!_initialized) 
		{
			return;
		}
		_deckProfiles.ResetToActive();
		updatePanel();
	}

	void initPanel()
	{
		_menuCards.Clear();
		for(int i = 0; i < CombatCardDeckSO.MaxCardsInDeck; ++i)
		{
			GameObject gb = Instantiate(_menuCard, this.transform);
			_menuCards.Add(gb.GetComponent<MenuCard>());
			gb.SetActive(false);
		}

		List<CardBase> _deck = _activeMenuDeck.GetCombatCards();
		for(int i = 0; i < _deck.Count; ++i)
		{
			_menuCards[i].SetParams(_deck[i]);
			if(!_menuCards[i].PlayerHasCard)
			{
				_menuCards[i].SetInvalid();
			}
			_menuCards[i].gameObject.SetActive(true);
		}
		_initialized = true;
	}

	void updatePanel()
	{
		//Debug.Log("updated");
		List<CardBase> _deck = _activeMenuDeck.GetCombatCards();

		int i = 0;
		for(i = 0; i < _deck.Count; ++i)
		{
			_menuCards[i].SetParams(_deck[i]);
			if(!_menuCards[i].PlayerHasCard)
			{
				_menuCards[i].SetInvalid();
			}
			_menuCards[i].gameObject.SetActive(true);
		}

		for(; i < _menuCards.Count; ++i)
		{
			_menuCards[i].gameObject.SetActive(false);
		}
	}
}
