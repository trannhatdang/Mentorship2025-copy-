using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CardInfo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
	[Header("Event Channels")]
	[SerializeField] CardBaseEventChannelSO _onMenuCardBaseChange;
	[SerializeField] CardBaseEventChannelSO _onMenuCardClicked;
	[SerializeField] VoidEventChannelSO _onActiveDeckChange;

	private Sprite _icon;
	private string _name = "";
	private string _descript = "";
	private string _effect = "";
	private int _fpCost = 0;
	private bool _lock = false;

	[Header("UI")]
	[SerializeField] TMP_Text _cardDescriptionText;
	[SerializeField] TMP_Text _cardEffectDescriptionText;
	[SerializeField] TMP_Text _inActiveDeckText;
	[SerializeField] TMP_Text _inInventoryText;
	[SerializeField] MenuCard _menuCard;

	[Header("Misc")]
	[SerializeField] GameObject _infoPanel;
	[SerializeField] ActiveMenuDeckSO _activeDeck;
	[SerializeField] InventorySO _inventory;

	void OnEnable()
	{
		_onMenuCardBaseChange.EventChannel += updateCard;
		_onMenuCardClicked.EventChannel += lockAndUpdateCard;
		_onActiveDeckChange.EventChannel += updateCurrentCard;
	}

	void OnDisable()
	{
		_onMenuCardBaseChange.EventChannel -= updateCard;
		_onMenuCardClicked.EventChannel -= lockAndUpdateCard;
		_onActiveDeckChange.EventChannel -= updateCurrentCard;
	}

	void Start()
	{
		Hide();
	}

	public void SetLock(bool val)
	{
		_lock = val;
		if(!_lock)
		{
			Hide();
		}
	}

	void lockAndUpdateCard(CardBase card)
	{
		_lock = true;
		_menuCard.SetParams(card);
		if(_menuCard.PlayerHasCard)
		{
			_cardDescriptionText.text = _menuCard.Card.GetCardInfo().cardDescription;
			_cardEffectDescriptionText.text = _menuCard.Card.GetCardInfo().cardEffectDescription;
			_inActiveDeckText.text = _activeDeck.GetCardCount(card).ToString() + "/" + CombatCardDeckSO.DuplicateCardsLimit.ToString();
			_inInventoryText.text = "Inventory: " + _inventory.GetCardCount(card).ToString();
		}
		else
		{
			_menuCard.SetInvalid();
			_cardDescriptionText.text = "Invalid";
			_cardEffectDescriptionText.text = "Invalid";
			_inActiveDeckText.text = "Invalid";
			_inInventoryText.text = "Invalid";
		}

		Show();
	}

	void updateCard(CardBase card)
	{
		if(!card || _lock) 
		{
			return;
		}

		_menuCard.SetParams(card);
		if(_menuCard.PlayerHasCard)
		{
			_cardDescriptionText.text = card.GetCardInfo().cardDescription;
			_cardEffectDescriptionText.text = card.GetCardInfo().cardEffectDescription;
			_inActiveDeckText.text = _activeDeck.GetCardCount(card).ToString() + "/" + CombatCardDeckSO.DuplicateCardsLimit.ToString();
			_inInventoryText.text = "Inventory: " + _inventory.GetCardCount(card).ToString();
		}
		else
		{
			_menuCard.SetInvalid();
			_cardDescriptionText.text = "Invalid";
			_cardEffectDescriptionText.text = "Invalid";
			_inActiveDeckText.text = "Invalid";
			_inInventoryText.text = "Invalid";
		}

		Show();
	}

	void updateCurrentCard()
	{
		if(!_menuCard) 
		{
			return;
		}
		if(_menuCard.PlayerHasCard)
		{
			_cardDescriptionText.text = _menuCard.Card.GetCardInfo().cardDescription;
			_cardEffectDescriptionText.text = _menuCard.Card.GetCardInfo().cardEffectDescription;
			_inActiveDeckText.text = _activeDeck.GetCardCount(_menuCard.Card).ToString() + "/" + CombatCardDeckSO.DuplicateCardsLimit.ToString();
			_inInventoryText.text = "Inventory: " + _inventory.GetCardCount(_menuCard.Card).ToString();
		}
		else
		{
			_menuCard.SetInvalid();
			_cardDescriptionText.text = "Invalid";
			_cardEffectDescriptionText.text = "Invalid";
			_inActiveDeckText.text = "Invalid";
			_inInventoryText.text = "Invalid";
		}
	}

	void Show()
	{
		_infoPanel.SetActive(true);
		_menuCard.gameObject.SetActive(true);
	}

	void Hide()
	{
		_infoPanel.SetActive(false);
		_menuCard.gameObject.SetActive(false);
	}
}
