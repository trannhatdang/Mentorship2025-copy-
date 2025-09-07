using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.EventSystems;
using TMPro;

public class MenuCard : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField] CardInfoEventChannelSO _cardEnterEC;
	[SerializeField] VoidEventChannelSO _cardExitEC;
	[SerializeField] CardMaterialsSO _cardMaterials;

	private bool _initialized = false;
	private CardInfoSO _cardInfo;

	[SerializeField] Image _img;
	[SerializeField] Image _emotionLayer;
	[SerializeField] TMP_Text _nameText;
	[SerializeField] TMP_Text _fpCostText;
	
	[SerializeField] GameObject InfoPanel;

	void Start()
	{
		List<Transform> children = GetComponentsInChildren<Transform>().ToList();

		if(_initialized) return;
		foreach(var child in children)
		{
			if(child == this.gameObject.transform) 
			{
				continue;
			}
			child.gameObject.SetActive(false);
		}
	}

	public void SetParams(CardInfoSO CardInfo)
	{
		if(_initialized) return;
		_initialized = true;
		
		List<Transform> children = GetComponentsInChildren<Transform>(true).ToList();

		foreach(var child in children)
		{
			child.gameObject.SetActive(true);
		}

		_cardInfo = CardInfo;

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
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if(!_initialized) return;
		_cardEnterEC.RaiseEvent(_cardInfo);
	}

	public void OnPointerExit(PointerEventData eventData_)
	{
		if(!_initialized) return;
		_cardExitEC.RaiseEvent();
	}
}
