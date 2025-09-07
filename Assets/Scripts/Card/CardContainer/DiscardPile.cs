using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class DiscardPile : MonoBehaviour
{
	public List<CardBase> CardList 
	{
		get => _cardList;
		set {;}
	}
	private List<CardBase> _cardList = new List<CardBase>();

	public void Add(CardBase card)
	{
		_cardList.Add(card);
	}

	public void Clear()
	{
		_cardList.Clear();
	}
}
