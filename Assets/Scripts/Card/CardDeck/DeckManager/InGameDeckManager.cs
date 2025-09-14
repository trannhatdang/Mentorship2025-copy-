using System.Collections.Generic;
public class InGameDeckManager : IDeckManager
{
	private readonly CombatCardDeckSO _deck;
	private readonly AllCardsSO _allCards;

	private readonly CardBaseEventChannelSO _onCardChangeCount;
	private readonly VoidEventChannelSO _onDeckChange;

	public int GetCardCount(CardBase _card)
	{
		return _deck.GetCardCount(_card);
	}
	public int GetMaxCardDupe()
	{
		return _deck.DuplicateCardsLimit;
	}
	public int GetMaxNumCardsInDeck()
	{
		return _deck.MaxCardsInDeck;
	}
	public List<CardBase> GetDeck()
	{
		List<CardBase> retval = new List<CardBase>();
		List<CardBase> activeDeck = _deck.GetCombatCards();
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

	public bool AddCard(CardBase _card)
	{
		return false;
	}

	public bool RemoveCard(CardBase _card)
	{
		return false;
	}
}
