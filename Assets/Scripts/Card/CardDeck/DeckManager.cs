using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class DeckManager : MonoBehaviour
{
	public static DeckManager Instance {get; private set;}
	[SerializeField] CombatCardDeckSO _activeCombatCardDeck;
	[SerializeField] TotalCardDeckSO _playerInventory;
	[SerializeField] AllCardsSO _allCards;

	[SerializeField] List<CombatCardDeckSO> _combatCardDeckProfiles;
	[SerializeField] List<CombatCardDeckSO> _combatCardDeckPresets;

	[SerializeField] CardBaseEventChannelSO _onCardChangeCount;
	[SerializeField] VoidEventChannelSO _onDeckChange;

	private List<MenuCard> _deckMenuCards = new List<MenuCard>();
	private List<MenuCard> _inventoryCards = new List<MenuCard>();

	void Awake()
	{
		if(Instance != null && Instance != this)
		{
			Destroy(this.gameObject);
		}
		else
		{
			Instance = this;
		}
		// DontDestroyOnLoad(this.gameObject);
	}

	void Start()
	{

	}

	public MenuCard GetDeckMenuCard()
	{

	}

	public MenuCard GetInventoryMenuCard()
	{

	}

	public int GetCardCountInActiveDeck(CardBase _card)
	{
		return _activeCombatCardDeck.GetCardCount(_card);
	}
	public int GetCardCountInInventory(CardBase _card)
	{
		return _playerInventory.GetCardCount(_card);
	}
	public int GetMaxCardDupe()
	{
		return _activeCombatCardDeck.DuplicateCardsLimit;
	}
	public int GetMaxNumCardsInDeck()
	{
		return _activeCombatCardDeck.MaxCardsInDeck;
	}
	public List<CardBase> GetAllCards()
	{
		List<CardBase> retval = new List<CardBase>();
		List<CardBase> allCards = _allCards.GetAllCards();
		foreach(CardBase card in allCards)
		{
			retval.Add(card);
		}
		return retval;
	}
	public List<CardBase> GetPlayerInventory()
	{
		List<CardBase> retval = new List<CardBase>();
		List<CardBase> playerInven = _playerInventory.GetAllCards();
		foreach(CardBase card in playerInven)
		{
			retval.Add(card);
		}
		return retval;
	}
	public List<CardBase> GetActiveDeck()
	{
		List<CardBase> retval = new List<CardBase>();
		List<CardBase> activeDeck = _activeCombatCardDeck.GetCombatCards();
		foreach(CardBase card in activeDeck)
		{
			retval.Add(card);
		}
		return retval;
	}
	public List<CardBase> Search(string input)
	{
		return _allCards.Search(input);
	}

	public void ChangeDeck(int profileID)
	{
		_activeCombatCardDeck = _combatCardDeckProfiles[profileID];
		_onDeckChange.RaiseEvent();
	}
	public bool AddCard(CardBase _card)
	{
		int currNum = _activeCombatCardDeck.GetCardCount(_card);
		int inventoryNum = _playerInventory.GetCardCount(_card);
		int maxNum = _activeCombatCardDeck.DuplicateCardsLimit;

		if(currNum >= maxNum || currNum >= inventoryNum)
		{
			return false;
		}

		_activeCombatCardDeck.AddCard(_card);
		_onCardChangeCount.RaiseEvent(_card);
		return true;
	}

	public bool RemoveCard(CardBase _card)
	{
		int currNum = _activeCombatCardDeck.GetCardCount(_card);
		if(currNum <= 0)
		{
			return false;
		}

		_activeCombatCardDeck.RemoveCard(_card);
		_onCardChangeCount.RaiseEvent(_card);
		return true;

	}
}
