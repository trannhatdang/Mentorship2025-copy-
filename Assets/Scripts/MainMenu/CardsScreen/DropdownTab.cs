using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class DropdownTab : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField] int val;
	RectTransform _rectTransform;
	Vector3 _showPos;
	Vector3 _hidePos;

	void Start()
	{
		_hidePos = transform.localPosition;
		_showPos = transform.localPosition + new Vector3(0, val, 0);
		_rectTransform = (transform as RectTransform);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_rectTransform.DOLocalMove(_showPos, .25f).SetEase(Ease.OutQuad);
	}
	
	public void OnPointerExit(PointerEventData eventData)
	{
		_rectTransform.DOLocalMove(_hidePos, .25f).SetEase(Ease.OutQuad);
	}
}
