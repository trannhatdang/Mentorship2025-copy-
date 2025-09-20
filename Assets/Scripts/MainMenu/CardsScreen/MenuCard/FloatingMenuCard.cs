using UnityEngine;
using UnityEngine.EventSystems;

public class FloatingMenuCard : MonoBehaviour, IPointerClickHandler
{
	private MenuCard _menuCard;
	void Start()
	{
		_menuCard = GetComponent<MenuCard>();
	}
	public void OnPointerClick(PointerEventData eventData)
	{
		Debug.Log("HI");
	}
	public void BeginDrag(CardBase card, Vector2 pos)
	{
		_menuCard.SetParams(card);
		if(!_menuCard.PlayerHasCard)
		{
			return;
		}
		(transform as RectTransform).position = (Vector3)pos;	
		gameObject.SetActive(true);
	}

	public void OnDrag(Vector3 delta)
	{
		if(!_menuCard.PlayerHasCard)
		{
			return;
		}
		(transform as RectTransform).position += delta;
	}

	public void EndDrag()
	{
		if(!_menuCard.PlayerHasCard)
		{
			return;
		}
		gameObject.SetActive(false);
	}
}
