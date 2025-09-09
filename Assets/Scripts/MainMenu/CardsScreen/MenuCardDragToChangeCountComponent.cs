using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(MenuCard))]
public class MenuCardDragToChangeCountComponent : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
	private MenuCard _menuCard;
	private RectTransform _rectTransform;

	void Start()
	{
		_menuCard = GetComponent<MenuCard>();
		_rectTransform = GetComponent<RectTransform>();
	}

    public void OnBeginDrag(PointerEventData eventData)
    {
    }

    public void OnDrag(PointerEventData eventData)
    {
	_rectTransform.position += (Vector3)eventData.delta;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
    }


}
