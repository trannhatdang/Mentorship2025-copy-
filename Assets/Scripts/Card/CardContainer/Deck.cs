using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class Deck : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
	[SerializeField] Sprite _hover;
	[SerializeField] CardContainer _cardContainer;
	[SerializeField] CombatCardDeckSO _combatCardDeckSO;
	[SerializeField] GameObject _mainPanel;
	[SerializeField] GameObject _deckPanel;
	[SerializeField] GameObject _menuCard;
	private List<MenuCard> _menuCards = new List<MenuCard>();
	private Sprite _normal;
	private Image _img;
	private int _maxNum;

	void Start()
	{
		_maxNum = _combatCardDeckSO.maxCardsBeforeCombat;
		_img = GetComponent<Image>();
		_normal = _img.sprite;

		for(int i = 0; i < _maxNum; ++i)
		{
			_menuCards.Add(Instantiate(_menuCard, _deckPanel.transform).GetComponent<MenuCard>());
			_menuCards[i].gameObject.SetActive(false);
		}
	}

	void updatePanel()
	{
		List<CardBase> remcards = _cardContainer.RemainingCardsInDeck;
		for(int i = 0; i < remcards.Count; ++i)
		{
			_menuCards[i].SetParams(remcards[i].GetCardInfo());
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		_mainPanel.SetActive(true);
		updatePanel();
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_img.sprite = _hover;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_img.sprite = _normal;
	}

}
