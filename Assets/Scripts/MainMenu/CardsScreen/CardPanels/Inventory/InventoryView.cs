using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class InventoryView : MonoBehaviour
{
	private List<MenuCard> _menuCards = new List<MenuCard>();
	[SerializeField] GameObject _menuCard;
	[SerializeField] GameObject _notAvailableImage;
	[SerializeField] InventorySO _inventory;
	[SerializeField] AllCardsSO _playerAllCards;

	private int _numUniqueCardsInInven = 0;

	void Start()
	{
		initPanel();
	}

	public string GetCompletion()
	{
		return Mathf.Floor(((_numUniqueCardsInInven * 100f)/_playerAllCards.GetAllCards().Count)).ToString();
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

			if(!_inventory.Contains(card))
			{
				GameObject nagb = Instantiate(_notAvailableImage, _menuCards[_menuCards.Count-1].gameObject.transform);
				nagb.SetActive(true);
			}
			else
			{
				_menuCards[_menuCards.Count-1].SetParams(card);
				_numUniqueCardsInInven++;
			}
			_menuCards[_menuCards.Count-1].gameObject.SetActive(true);
		}
	}
}
