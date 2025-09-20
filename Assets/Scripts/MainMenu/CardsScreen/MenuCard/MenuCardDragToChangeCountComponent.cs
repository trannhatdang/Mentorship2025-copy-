using UnityEngine;
using UnityEngine.EventSystems;

public class MenuCardDragToChangeCountComponent : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerDownHandler, IPointerUpHandler
{
	[SerializeField] bool _addition = false;
	[SerializeField] FloatingMenuCard _floatingMenuCard;
	[SerializeField] ActiveMenuDeckSO _activeDeck;
	[Header("EventChannels")]
	[SerializeField] VoidEventChannelSO _activateEvent;
	[SerializeField] VoidEventChannelSO _deactivateEvent;
	[SerializeField] bool _canChangeCount = false;
	private MenuCard _menuCard;
	private RectTransform _rectTransform;
	private Vector3 _originalPosition;

	void OnEnable()
	{
		_activateEvent.EventChannel += activate;
		_deactivateEvent.EventChannel += deactivate;
	}

	void OnDisable()
	{
		_activateEvent.EventChannel -= activate;
		_deactivateEvent.EventChannel -= deactivate;
	}

	void Start()
	{
		_menuCard = GetComponentInChildren<MenuCard>();
		_rectTransform = GetComponent<RectTransform>();
	}

	void activate()
	{
		_canChangeCount = true;
	}

	void deactivate()
	{
		_canChangeCount = false;
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		_floatingMenuCard.BeginDrag(_menuCard.Card, eventData.position);
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		_floatingMenuCard.EndDrag();
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		_canChangeCount = false;
		_floatingMenuCard.BeginDrag(_menuCard.Card, eventData.position);
	}

	public void OnDrag(PointerEventData eventData)
	{
		//_rectTransform.position += (Vector3)eventData.delta;
		_floatingMenuCard.OnDrag((Vector3)eventData.delta);
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		_floatingMenuCard.EndDrag();
		if(!_canChangeCount) return;
		if(_addition)
		{
			_activeDeck.AddCard(_menuCard.Card);
		}
		else
		{
			_activeDeck.RemoveCard(_menuCard.Card);
		}
	}


}
