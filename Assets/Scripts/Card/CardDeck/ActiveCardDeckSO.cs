using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ActiveCardDeckSO", menuName = "Card/ActiveCardDeckSO")]
public class ActiveCardDeckSO : ScriptableObject
{
	public CombatCardDeckSO ReferenceDeck {get; private set;}
	[SerializeField] protected VoidEventChannelSO ReferenceDeckChanged;
	[SerializeField] protected InventorySO _inventory;

	public void SetRefDeck(CombatCardDeckSO referenceDeck)
	{
		this.ReferenceDeck = referenceDeck;
		ReferenceDeckChanged?.RaiseEvent();
	}

	public List<CardBase> GetCombatCards()
	{
		return ReferenceDeck.GetCombatCards();
	}
	
	public bool AddCard(CardBase card)
	{
		return ReferenceDeck.AddCard(card);
	}

	public bool RemoveCard(CardBase card)
	{
		return ReferenceDeck.RemoveCard(card);
	}

	public int GetCardCount(CardBase card)
	{
		return ReferenceDeck.GetCardCount(card);
	}

	public int Count()
	{
		return ReferenceDeck.Count();
	}

	public bool HasInvalidCards()
	{
		List<CardBase> combatCards = GetCombatCards();

		foreach(var card in combatCards)
		{
			if(!_inventory.Contains(card))
			{
				return true;
			}
		}
		return false;
	}

	public CardBase HasTooManyCards()
	{
		return ReferenceDeck.CheckTooManyCards();
	}
}
