using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.EventSystems;
using TMPro;

public class MenuCard : MonoBehaviour, IPointerClickHandler, IPointerExitHandler, IPointerEnterHandler
{
	[SerializeField] CardBaseEventChannelSO _menuCardChangeEC;
	[SerializeField] CardMaterialsSO _cardMaterials;

	[SerializeField] Image _img;
	[SerializeField] Image _emotionLayer;
	[SerializeField] TMP_Text _nameText;
	[SerializeField] TMP_Text _fpCostText;

	public CardBase card {get; private set;}

	private bool _initialized = false;
	private CardInfoSO _cardInfo;
	private Outline _outline;

	void Start()
	{
		_outline = GetComponentInChildren<Outline>();
		_outline.enabled = false;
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
			card = _inCard;
		}
		_cardInfo = card.GetCardInfo();

		
		List<Transform> children = GetComponentsInChildren<Transform>(true).ToList();

		foreach(var child in children)
		{
			child.gameObject.SetActive(true);
		}

		_img.sprite = _cardInfo.cardIcon;
		_nameText.text = _cardInfo.cardName;
		_fpCostText.text = _cardInfo.fpCost.ToString();
		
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

	public void OnPointerClick(PointerEventData eventData)
	{
		if(!_initialized) return;
		//_menuCardEnterEC?.RaiseEvent(_cardInfo);
		_menuCardChangeEC?.RaiseEvent(card);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if(_outline)
		{
			_outline.enabled = true;
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if(_outline)
		{
			_outline.enabled = false;
		}
	}

	void OnDestroy()
	{
		Debug.Log("Destroyed" + _nameText.text);

	}
}
