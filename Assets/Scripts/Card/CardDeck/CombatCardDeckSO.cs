using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CombatCardDeckSO", menuName = "Card/CombatCardDeckSO")]
public class CombatCardDeckSO : ScriptableObject
{
    [SerializeField] private List<CardBase> _combatCards;
    [SerializeField] private InventorySO _inventory;
    [Header("EventChannels")]
    [SerializeField] private VoidEventChannelSO _onChangeCardsInDeck;
    public const int MaxCardsInDeck = 40;
    public const int MinCardsInDeck = 20;
    public const int DuplicateCardsLimit = 3;

    public void Copy(CombatCardDeckSO other)
    {
	_combatCards.Clear();
	foreach(var card in other.GetCombatCards())
	{
		_combatCards.Add(card);
	}
	_onChangeCardsInDeck?.RaiseEvent();
    }
    public virtual List<CardBase> GetCombatCards()
    {
	CheckDupe();
        return _combatCards;
    }
    public bool AddCard(CardBase card)
    {
        if (_combatCards.Count >= MaxCardsInDeck || GetCardCount(card) >= _inventory.GetCardCount(card) || CheckDupe(card))
	{
		return false;
	}

        _combatCards.Add(card);
	_onChangeCardsInDeck?.RaiseEvent();
        return true;
    }
    public bool RemoveCard(CardBase card)
    {
	if(!_combatCards.Contains(card))
	{
		return false;
	}

	_combatCards.Remove(card);
	_onChangeCardsInDeck?.RaiseEvent();
	return true;
    }
    public int GetCardCount(CardBase _in)
    {
	int retval = 0;
	foreach(var card in _combatCards)
	{
		if(card == _in)
		{
			retval++;
		}
	}
	return retval;
    }
    public int Count()
    {
	    return _combatCards.Count;
    }
    public CardBase CheckTooManyCards()
    {
	Dictionary<CardBase, int> _duplicateDict = new Dictionary<CardBase, int>();
	for(int i = 0; i < _combatCards.Count; ++i)
	{
		int temp = 0;
		if(_duplicateDict.TryGetValue(_combatCards[i], out temp))
		{
			if(temp >= DuplicateCardsLimit)
			{
				return _combatCards[i];
			}
		}
		else
		{
			_duplicateDict.TryAdd(_combatCards[i], 1);
		}
	}

	return null;
    }
    void CheckDupe()
    {
	Dictionary<CardBase, int> _duplicateDict = new Dictionary<CardBase, int>();
	for(int i = 0; i < _combatCards.Count; ++i)
	{
		int temp = 0;
		if(_duplicateDict.TryGetValue(_combatCards[i], out temp))
		{
			if(temp >= DuplicateCardsLimit)
			{
				_combatCards.RemoveAt(i);
				i--;
			}
			else
			{
				_duplicateDict[_combatCards[i]]++;
			}
		}
		else
		{
			_duplicateDict.TryAdd(_combatCards[i], 1);
		}
	}
    }
    bool CheckDupe(CardBase card)
    {
	Dictionary<CardBase, int> _duplicateDict = new Dictionary<CardBase, int>();
	int temp = 0;
	for(int i = 0; i < _combatCards.Count; ++i)
	{
		if(_duplicateDict.TryGetValue(_combatCards[i], out temp))
		{
			if(temp >= DuplicateCardsLimit)
			{
				_combatCards.RemoveAt(i);
				i--;
			}
			else
			{
				_duplicateDict[_combatCards[i]]++;
			}
		}
		else
		{
			_duplicateDict.TryAdd(_combatCards[i], 1);
		}
	}

	temp = 0;
	if(_duplicateDict.TryGetValue(card, out temp))
	{
		if(temp >= DuplicateCardsLimit)
		{
			return true;
		}
		return false;
	}
	else
	{
		return false;
	}
    }
    // This function is called to choose 8 cards from total card deck before getting combat.
    public void Init() { }
}
