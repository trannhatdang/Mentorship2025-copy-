using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class ResultCard : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
	[SerializeField] private MenuCard _menuCard;
	[SerializeField] private TMP_Text _cardName;
	[SerializeField] private TMP_Text _inInventoryText;
	[SerializeField] private TMP_Text _inActiveDeckText;
	[SerializeField] private ActiveMenuDeckSO _activeDeck;
	[SerializeField] private InventorySO _inventory;

	[Header("EventChannels")]
	[SerializeField] VoidEventChannelSO _onResultCardClicked;
	[SerializeField] VoidEventChannelSO _onResultCardDoubleClicked;
	[SerializeField] VoidEventChannelSO _onActiveDeckChange;

	private bool _initialized = false;
	private CardBase _card;

	void OnEnable()
	{
		_onActiveDeckChange.EventChannel += updateResultCard;
		if(_initialized)
		{
			updateResultCard();
		}
	}

	void OnDisable()
	{
		_onActiveDeckChange.EventChannel -= updateResultCard;
	}

	void updateResultCard()
	{
		_inActiveDeckText.text = "Deck: " + _activeDeck.GetCardCount(_card) + "/" + CombatCardDeckSO.DuplicateCardsLimit;
		_inInventoryText.text = "Inventory: " + _inventory.GetCardCount(_card);
	}

	public void SetParams(CardBase card)
	{
		_initialized = true;
		_card = card;
		_menuCard.SetParams(card);

		_cardName.text = card.GetCardInfo().cardName;
		updateResultCard();
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_menuCard.OnPointerEnter(eventData);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_menuCard.OnPointerExit(eventData);
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		_menuCard.OnPointerClick(eventData);
	}
}
