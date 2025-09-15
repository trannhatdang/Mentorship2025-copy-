using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName="DiscardPileSO", menuName="Card/DiscardPileSO")]
public class DiscardPileSO : ScriptableObject
{
	[SerializeField] List<CardBase> _discardedCards;
	[SerializeField] VoidEventChannelSO _onDiscardPileChange;

	public void Add(CardBase card)
	{
		_discardedCards.Add(card);
		_onDiscardPileChange.RaiseEvent();
	}

	public void Clear()
	{
		_discardedCards.Clear();
		_onDiscardPileChange.RaiseEvent();
	}

	public List<CardBase> GetDiscardedCards()
	{
		return _discardedCards;
	}
}
