using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class InventoryView : MonoBehaviour
{
	private List<MenuCard> _menuCards = new List<MenuCard>();
	[SerializeField] GameObject _menuCard;
	[SerializeField] GameObject _fadeImage;
	void OnEnable()
	{
		SceneManager.sceneLoaded += OnSceneLoaded;
		initPanel();
	}
	void OnDisable()
	{
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}
	void Start()
	{
	}

	void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		initPanel();
	}

	void initPanel()
	{
		_menuCards.Clear();
		List<CardBase> _playerInven = DeckManager.Instance.GetPlayerInventory();
		List<CardBase> _allCards = DeckManager.Instance.GetAllCards();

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
