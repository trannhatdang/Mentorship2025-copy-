using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine.UI;

public class CardInventory : MonoBehaviour
{
	[SerializeField] private GameObject _menuCard;
	[SerializeField] private CombatCardDeckSO _cardDeck;
	
	void Start()
	{
		List<CardBase> _list = _cardDeck.GetCombatCards();

		foreach(CardBase card in _list)
		{
			GameObject gb = Instantiate(_menuCard, this.transform);
			gb.GetComponent<MenuCard>().SetParams(card.GetCardInfo());
		}
	}

	void UpdatePanel()
	{

	}
}
