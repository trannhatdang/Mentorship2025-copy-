using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CardInfo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
	[Header("Event Channels")]
	[SerializeField] CardBaseEventChannelSO _onMenuCardBaseChange;
	[SerializeField] CardBaseEventChannelSO _onChangeCardCountInDeck;
	[SerializeField] CardBaseEventChannelSO _onChangeCardCountInInventory;
	[SerializeField] VoidEventChannelSO _exitMenuCard;

	private Sprite _icon;
	private string _name = "";
	private string _descript = "";
	private string _effect = "";
	private int _fpCost = 0;

	[Header("UI")]
	[SerializeField] CardMaterialsSO _cardMaterials;
	[SerializeField] Image _img;
	[SerializeField] Image _emotionLayer;
	[SerializeField] TMP_Text _nameText;
	[SerializeField] TMP_Text _descriptText;
	[SerializeField] TMP_Text _effectText;
	[SerializeField] TMP_Text _fpCostText;
	[SerializeField] TMP_Text _cardCountInDeckText;
	[SerializeField] TMP_Text _cardCountInInventoryText;
	[SerializeField] EmotionState _cardEmotion;

	[Header("Misc")]
	[SerializeField] GameObject _infoPanel;
	[SerializeField] GameObject _cardImage;
	[SerializeField] CombatCardDeckSO _activeDeck;
	[SerializeField] InventorySO _inventory;

	void OnEnable()
	{
		_onMenuCardBaseChange.EventChannel += UpdateCard;
		_onChangeCardCountInDeck.EventChannel += UpdateCard;
		_onChangeCardCountInInventory.EventChannel += UpdateCard;
		_exitMenuCard.EventChannel += Hide;
	}

	void OnDisable()
	{
		_onMenuCardBaseChange.EventChannel -= UpdateCard;
		_onChangeCardCountInDeck.EventChannel -= UpdateCard;
		_onChangeCardCountInInventory.EventChannel -= UpdateCard;
		_exitMenuCard.EventChannel -= Hide;
	}

	void UpdateCard(CardBase card)
	{
		if(!card) return;
		CardInfoSO _cardInfo = card.GetCardInfo();

		_icon = _cardInfo.cardIcon;
		_name = _cardInfo.cardName;
		_descript = _cardInfo.cardDescription;
		_effect = _cardInfo.cardEffectDescription;
		_fpCost = _cardInfo.fpCost;
		_cardEmotion = _cardInfo.emotionChange;
		_cardCountInDeckText.text = "In Deck: " + _activeDeck.GetCardCount(card).ToString() + "/" + _activeDeck.DuplicateCardsLimit.ToString();
		_cardCountInInventoryText.text = "In Inventory: " + _inventory.GetCardCount(card).ToString();

		UpdatePanel();
		Show();
	}

	void Show()
	{
		_infoPanel.SetActive(true);
		_cardImage.SetActive(true);
	}

	void Hide()
	{
		_infoPanel.SetActive(false);
		_cardImage.SetActive(false);
	}

	void UpdatePanel()
	{
		_img.sprite = _icon;
		_nameText.text = _name;
		_descriptText.text = _descript;
		_effectText.text = _effect;
		_fpCostText.text = _fpCost.ToString();

		switch(_cardEmotion)
		{
			case EmotionState.Joy:
				_emotionLayer.material = _cardMaterials.JoyMaterial;
				break;
			case EmotionState.Sorrow:
				_emotionLayer.material = _cardMaterials.SorrowMaterial;
				break;
			case EmotionState.Anger:
				_emotionLayer.material = _cardMaterials.AngerMaterial;
				break;
			case EmotionState.Fear:
				_emotionLayer.material = _cardMaterials.FearMaterial;
				break;
			default:
				break;
		}
	}
}
