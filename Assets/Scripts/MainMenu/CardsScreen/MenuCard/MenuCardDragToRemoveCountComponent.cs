using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(MenuCard))]
public class MenuCardDragToRemoveCountComponent : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
	[SerializeField] BoolEventChannelSO _changeCountTrigger;
	private bool _canChangeCount = false;
	private MenuCard _menuCard;
	private RectTransform _rectTransform;
	private Vector3 _originalPosition;

	void OnEnable()
	{
		_changeCountTrigger.EventChannel += trigger;
	}

	void OnDisable()
	{
		_changeCountTrigger.EventChannel -= trigger;
	}

	void Start()
	{
		_menuCard = GetComponent<MenuCard>();
		_rectTransform = GetComponent<RectTransform>();
	}

	void trigger(bool in_val)
	{
		_canChangeCount = in_val;
	}

    public void OnBeginDrag(PointerEventData eventData)
    {
	_originalPosition = _rectTransform.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
	_rectTransform.position += (Vector3)eventData.delta;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
	if(!_canChangeCount)
	{
		//DeckManager.Instance.RemoveCard(_menuCard.card);
	}
	_rectTransform.position = _originalPosition;
    }


}
