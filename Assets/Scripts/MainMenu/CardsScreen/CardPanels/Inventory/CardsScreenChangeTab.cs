using UnityEngine;
using UnityEngine.EventSystems;
using CardsScreen;

public class CardChangeTab : MonoBehaviour, IPointerClickHandler
{
	[SerializeField] CardsScreenManager _manager;
	[SerializeField] CardsScreenTabs _tab;

	public void OnPointerClick(PointerEventData eventData)
	{
		_manager.ChangeTab(_tab);
	}
} 
