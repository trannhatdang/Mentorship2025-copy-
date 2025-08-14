using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class CardListRow : MonoBehaviour
{
	[SerializeField] List<MenuCard> _cards = new List<MenuCard>();
	private int _currHighestCard = 0;

	void Start()
	{
	}

	public void AddCard(CardInfoSO _card)
	{
		if(_cards.Count() == 0)
		{
			_cards = GetComponentsInChildren<MenuCard>(true).ToList();
		}
		
		if(IsFull()) 
		{
			return;
		}
		_cards[_currHighestCard].SetParam(_card);
		_currHighestCard++;
	}

	public bool IsFull()
	{
		if(_currHighestCard >= 4)
		{
			return true;
		}
		return false;
	}


}
