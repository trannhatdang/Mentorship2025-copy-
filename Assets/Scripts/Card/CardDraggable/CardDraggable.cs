using UnityEngine;
using UnityEngine.EventSystems;

public class CardDraggable : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerMoveHandler
{
	[SerializeField] private bool _dragging = false;
	private CardBase _cardBase;
	private RectTransform _rectTransform;
	private RectTransform _parent;
	void Start()
	{
		_cardBase = GetComponent<CardBase>();
		_rectTransform = this.transform as RectTransform;
		_parent = this.gameObject.transform.parent.transform as RectTransform;
	}

	public void OnPointerMove(PointerEventData eventData)
	{
		if(!_dragging) 
		{
			return;
		}

		_rectTransform.position = Vector3.Lerp(_rectTransform.position, eventData.position, 0.5f);
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		_dragging = true;
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		_dragging = false;
		if(_parent.rect.Overlaps(_rectTransform.rect))
		{
			return;
		}
		Debug.Log("escaped parent");
	}
}
