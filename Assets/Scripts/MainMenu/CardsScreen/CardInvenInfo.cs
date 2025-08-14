using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CardInvenInfo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
	[SerializeField] CardInfoEventChannelSO _cardInfoEC;
	[SerializeField] VoidEventChannelSO _exitMenuCard;
	[SerializeField] CardMaterialsSO _cardMaterials;

	private Sprite _icon;
	private string _name = "";
	private string _descript = "";
	private string _effect = "";
	private int _fpCost = 0;

	[SerializeField] Image _img;
	[SerializeField] Image _emotionLayer;
	[SerializeField] TMP_Text _nameText;
	[SerializeField] TMP_Text _descriptText;
	[SerializeField] TMP_Text _effectText;
	[SerializeField] TMP_Text _fpCostText;
	[SerializeField] EmotionState _cardEmotion;

	[SerializeField] GameObject _infoPanel;
	[SerializeField] GameObject _cardImage;

	void OnEnable()
	{
		_cardInfoEC.EventChannel += UpdateCardInfo;
		_exitMenuCard.EventChannel += Hide;
	}

	void OnDisable()
	{
		_cardInfoEC.EventChannel -= UpdateCardInfo;
		_exitMenuCard.EventChannel -= Hide;
	}

    void UpdateCardInfo(CardInfoSO input)
    {
	_icon = input.cardIcon;
	_name = input.cardName;
	_descript = input.cardDescription;
	_effect = input.cardEffectDescription;
	_fpCost = input.fpCost;
	_cardEmotion = input.emotionChange;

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
