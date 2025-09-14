using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class AllCardsView : MonoBehaviour
{
	private List<MenuCard> _menuCards = new List<MenuCard>();
	[SerializeField] GameObject _menuCard;
	[SerializeField] GameObject _fadeImage;
	[SerializeField] InventorySO _inventory;
	[SerializeField] AllCardsSO _playerAllCards;
	void Start()
	{
		initPanel();
	}

	void initPanel()
	{
		_menuCards.Clear();
		List<CardBase> _inven = _inventory.GetInventory();
		List<CardBase> _allCards = _playerAllCards.GetAllCards();

		foreach(CardBase card in _allCards)
		{
			GameObject gb = Instantiate(_menuCard, this.transform);
			_menuCards.Add(gb.GetComponent<MenuCard>());

			if(!_playerInven.Contains(card))
			{
				GameObject figb = Instantiate(_fadeImage, _menuCards[_menuCards.Count-1].gameObject.transform);
				figb.SetActive(true);
			}
			else
			{
				_menuCards[_menuCards.Count-1].SetParams(card);
			}
			_menuCards[_menuCards.Count-1].gameObject.SetActive(true);
		}
	}
}
