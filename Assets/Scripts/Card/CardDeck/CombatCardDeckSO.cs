using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CombatCardDeckSO", menuName = "Card/CombatCardDeckSO")]
public class CombatCardDeckSO : ScriptableObject
{
    [SerializeField] private List<CardBase> _combatCards;
    [SerializeField] private TotalCardDeckSO _totalCardDeckSO;
    public int maxCardsBeforeCombat = 40;
    public int DuplicateCardsLimit = 4;

    public List<CardBase> GetCombatCards()
    {
	CheckDupe();
        return _combatCards;
    }
    public bool AddCard(CardBase card)
    {
        if (_combatCards.Count >= maxCardsBeforeCombat || CheckDupe(card)) return false;

        _combatCards.Add(card);
        return true;
    }
    public bool RemoveCard(CardBase card)
    {
	if(!_combatCards.Contains(card))
	{
		return false;
	}

	_combatCards.Remove(card);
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
		if(temp > 4)
		{
			return false;
		}
		return true;
	}
	else
	{
		return true;
	}
    }
    // This function is called to choose 8 cards from total card deck before getting combat.
    public void Init() { }
}
