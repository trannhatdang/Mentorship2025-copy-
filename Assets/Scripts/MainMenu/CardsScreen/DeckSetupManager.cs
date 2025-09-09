using UnityEngine;

public class DeckSetupManager : MonoBehaviour
{
	[SerializeField] CombatCardDeckSO _combatCardDeck;
	[SerializeField] TotalCardDeckSO _totalCardDeck;

	public bool AddCard(CardBase _card)
	{
		int currNum = _combatCardDeck.GetCardCount(_card);
		int inventoryNum = _totalCardDeck.GetCardCount(_card);
		int maxNum = _combatCardDeck.DuplicateCardsLimit;
		if(currNum >= maxNum || currNum >= inventoryNum)
		{
			return false;
		}

		_combatCardDeck.AddCard(_card);
		return true;
	}

	public bool RemoveCard(CardBase _card)
	{
		int currNum = _combatCardDeck.GetCardCount(_card);
		if(currNum <= 0)
		{
			return false;
		}

		_combatCardDeck.RemoveCard(_card);
		return true;

	}
}
