using UnityEngine;
using UnityEngine.EventSystems;

public class ResultCard : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private MenuCard _menuCard;
    void Start()
    {
	_menuCard = GetComponentInChildren<MenuCard>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
	    if(!_menuCard)
	    {
		_menuCard = GetComponentInChildren<MenuCard>();
	    }
	    _menuCard?.OnPointerEnter(eventData);
	    _menuCard?.OnPointerClick(eventData);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
	    _menuCard?.OnPointerExit(eventData);
    }

}
