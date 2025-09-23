using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.EventSystems;
using TMPro;

public class MenuCard : MonoBehaviour, IPointerClickHandler, IPointerExitHandler, IPointerEnterHandler
{
	[SerializeField] ActiveMenuDeckSO _activeDeck;
	[SerializeField] InventorySO _inventory;
	[SerializeField] CardMaterialsSO _cardMaterials;
	[SerializeField] Image _img;
	[SerializeField] Image _emotionLayer;
	[SerializeField] TMP_Text _nameText;
	[SerializeField] TMP_Text _fpCostText;
	[SerializeField] TMP_Text _shortDescription;

	[Header("EventChannels")]
	[SerializeField] CardBaseEventChannelSO _menuCardChanged;
	[SerializeField] CardBaseEventChannelSO _menuCardClicked;

	public CardBase Card {get; private set;}
	public bool PlayerHasCard
	{
		get
		{
			/*if(_inventory.Contains(Card))
			{
				Debug.Log("inven has " + Card.GetCardInfo().cardName);
				return true;
			}
			else
			{
				Debug.Log("inven doesn't have " + Card.GetCardInfo().cardName);
				return false;
			}*/
			if(!_initialized)
			{
				return true;
			}
			return _inventory.Contains(Card);
		}
		private set
		{
			;
		}
	}
	private bool _initialized = false;
	private CardInfoSO _cardInfo;
	private Outline _outline;

	void Start()
	{
		_outline = GetComponentInChildren<Outline>();

		if(_outline)
		{
			_outline.enabled = false;
		}
	}

	public void SetParams(CardBase _inCard = null)
	{
		_initialized = false;
		if(!_inCard)
		{
			return;
		}
		else
		{
			Card = _inCard;
		}
		
		List<Transform> children = GetComponentsInChildren<Transform>(true).ToList();

		foreach(var child in children)
		{
			child.gameObject.SetActive(true);
		}

		_cardInfo = Card.GetCardInfo();
		_img.sprite = _cardInfo.cardIcon;
		_img.color = Color.white;
		_nameText.text = _cardInfo.cardName;
		_fpCostText.text = "-"+_cardInfo.fpCost.ToString() + " fp";
		_shortDescription.text = _cardInfo.shortDescription;
		
		switch(_cardInfo.emotionChange)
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

		_initialized = true;

	}

	public void SetInvalid()
	{
		_img.color = new Color(1,1,1,0f);
		_nameText.text = "Invalid";
		_fpCostText.text = "Invalid";
		_shortDescription.text = "Invalid";
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if(!_initialized) 
		{
			return;
		}
		//_menuCardEnterEC?.RaiseEvent(_cardInfo);
		_menuCardClicked.RaiseEvent(Card);

		if(eventData.button == PointerEventData.InputButton.Right)
		{
			_activeDeck.RemoveCard(Card);
		}

		if(eventData.clickCount == 2 && PlayerHasCard)
		{
			_activeDeck.AddCard(Card);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if(_outline)
		{
			_outline.enabled = true;
		}
		_menuCardChanged.RaiseEvent(Card);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if(_outline)
		{
			_outline.enabled = false;
		}
	}
}
