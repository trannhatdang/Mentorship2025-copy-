using UnityEngine;
using System.Collections.Generic;
using CustomTrie;

[CreateAssetMenu(fileName = "AllCardsSO", menuName = "Card/AllCardsSO")]
public class AllCardsSO : ScriptableObject
{
	[SerializeField] private List<CardBase> _allCards;
	Trie<CardBase> _cardBaseTrie = new Trie<CardBase>();

	void OnEnable()
	{
		foreach(CardBase card in _allCards)
		{
			_cardBaseTrie.Insert(card.name.ToLower(), card);
		}
	}
	public void Add(CardBase card)
	{
		_allCards.Add(card);
		_cardBaseTrie.Insert(card.name.ToLower(), card);
	}
	public List<CardBase> GetAllCards()
	{
		return _allCards;
	}

	public List<CardBase> Search(string input)
	{
		List<CardBase> retval = _cardBaseTrie.SearchPrefixResults(input.ToLower());
		return retval;
	}

	public CardBase GetCard(CardBase card)
	{
		for(int i = 0; i < _allCards.Count; ++i)
		{
			if(_allCards[i].GetCardInfo().cardName == card.GetCardInfo().cardName)
			{
				return _allCards[i];
			}
		}
		return null;
	}
}
