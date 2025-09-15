using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CardInfo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
	[Header("Event Channels")]
	[SerializeField] CardBaseEventChannelSO _onMenuCardBaseChange;
	[SerializeField] CardBaseEventChannelSO _onMenuCardClicked;

	private Sprite _icon;
	private string _name = "";
	private string _descript = "";
	private string _effect = "";
	private int _fpCost = 0;
	private bool _lock = false;

	[Header("UI")]
	[SerializeField] TMP_Text _cardDescriptionText;
	[SerializeField] TMP_Text _cardEffectDescriptionText;
	[SerializeField] MenuCard _menuCard;

	[Header("Misc")]
	[SerializeField] GameObject _infoPanel;
	[SerializeField] CombatCardDeckSO _activeDeck;
	[SerializeField] InventorySO _inventory;

	void OnEnable()
	{
		_onMenuCardBaseChange.EventChannel += updateCard;
		_onMenuCardClicked.EventChannel += lockAndUpdateCard;
	}

	void OnDisable()
	{
		_onMenuCardBaseChange.EventChannel -= updateCard;
		_onMenuCardClicked.EventChannel -= lockAndUpdateCard;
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
		_cardDescriptionText.text = _menuCard.Card.GetCardInfo().cardDescription;
		_cardEffectDescriptionText.text = _menuCard.Card.GetCardInfo().cardEffectDescription;

		Show();
	}

	void updateCard(CardBase card)
	{
		if(!card || _lock) 
		{
			return;
		}


		_menuCard.SetParams(card);
		_cardDescriptionText.text = _menuCard.Card.GetCardInfo().cardDescription;
		_cardEffectDescriptionText.text = _menuCard.Card.GetCardInfo().cardEffectDescription;

		Show();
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
