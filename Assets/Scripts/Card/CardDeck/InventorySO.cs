using System.Collections.Generic;
using UnityEngine;

// This contains all cards in the game, including non-combat cards.
[CreateAssetMenu(fileName = "InventorySO", menuName = "Card/TotalCardDeckSO")]
public class InventorySO : ScriptableObject
{
    [SerializeField] private List<CardBase> _inventory;
    [SerializeField] private CardBaseEventChannelSO _onInventoryCardCountChange;
    public List<CardBase> GetInventory()
    {
        return _inventory;
    }
    public void AddCard(CardBase card)
    {
        _inventory.Add(card);
	_onInventoryCardCountChange.RaiseEvent(card);
    }
    public bool Contains(CardBase card)
    {
	return _inventory.Contains(card);
    }
    public int GetCardCount(CardBase _in)
    {
	int retval = 0;
	foreach(var card in _inventory)
	{
		if(card == _in)
		{
			retval++;
		}
	}
	return retval;
    }
}
