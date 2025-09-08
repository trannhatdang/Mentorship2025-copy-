using UnityEngine;

public class CardDeck : MonoBehaviour
{
	[SerializeField] CombatCardDeckSO _deck;
	[SerializeField] TotalCardDeckSO _totalCards;

	public void AddToDeck(CardBase card)
	{
		if(!CanAddCard(card))
		{
			return;
		}

		_deck.AddCard(card);
	}
	public bool CanAddCard(CardBase card)
	{
		int maxCardCount = _totalCards.GetCardCount(card);
		int currCardCount = _deck.GetCardCount(card);

		if(currCardCount >= maxCardCount)
		{
			return false;
		}
		else 
		{
			return true;
		}
	}

}
