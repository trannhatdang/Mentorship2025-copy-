using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

public class DiscardPile : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField] GameObject _mainPanel;
	[SerializeField] GameObject _discardPanel;
	[SerializeField] MenuCard _menuCard;
	[SerializeField] CombatCardDeckSO _combatCardDeckSO;
	[SerializeField] Sprite _hover;
	public List<CardBase> CardList 
	{
		get => _cardList;
		set {;}
	}
	private List<CardBase> _cardList = new List<CardBase>();

	private List<MenuCard> _menuCards = new List<MenuCard>();
	private int _maxCards;
	private int _currActiveIndex = 0;
	private Sprite _normal;
	private Image _img;

	void Start()
	{
		_maxCards = _combatCardDeckSO.GetCombatCards().Count;
		_img = GetComponent<Image>();
		_normal = _img.sprite;

		for(int i = 0; i < _maxCards; ++i)
		{
			_menuCards.Add(Instantiate(_menuCard, _discardPanel.transform).GetComponent<MenuCard>());
			_menuCards[i].gameObject.SetActive(false);
		}
	}

	public void Add(CardBase card)
	{
		_cardList.Add(card);
		_menuCards[_currActiveIndex].SetParams(card.GetCardInfo());
		_menuCards[_currActiveIndex++].gameObject.SetActive(true);
	}

	public void Clear()
	{
		_cardList.Clear();
		_currActiveIndex = 0;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		_mainPanel.SetActive(true);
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
