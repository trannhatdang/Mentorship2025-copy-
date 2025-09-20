using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ActiveCardDeckSO", menuName = "Card/ActiveCardDeckSO")]
public class ActiveCardDeckSO : ScriptableObject
{
	[SerializeField] protected CombatCardDeckSO _refDeck;
	[SerializeField] protected VoidEventChannelSO _refDeckChanged;

	public void SetRefDeck(CombatCardDeckSO _refDeck)
	{
		this._refDeck = _refDeck;
		_refDeckChanged?.RaiseEvent();
	}

	public List<CardBase> GetCombatCards()
	{
		return _refDeck.GetCombatCards();
	}
	
	public bool AddCard(CardBase card)
	{
		return _refDeck.AddCard(card);
	}

	public bool RemoveCard(CardBase card)
	{
		return _refDeck.RemoveCard(card);
	}

	public int GetCardCount(CardBase card)
	{
		return _refDeck.GetCardCount(card);
	}

	public int Count()
	{
		return _refDeck.Count();
	}
}

