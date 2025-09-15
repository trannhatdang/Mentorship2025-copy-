using UnityEngine;

public class FloatingMenuCard : MonoBehaviour
{
	private MenuCard _menuCard;
	void Start()
	{
		_menuCard = GetComponent<MenuCard>();
	}
	public void BeginDrag(CardBase card, Vector2 pos)
	{
		_menuCard.SetParams(card);
		(transform as RectTransform).position = (Vector3)pos;	
		gameObject.SetActive(true);
	}

	public void OnDrag(Vector3 delta)
	{
		(transform as RectTransform).position += delta;
	}

	public void EndDrag()
	{
		gameObject.SetActive(false);
	}
}
