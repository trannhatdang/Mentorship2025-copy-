using UnityEngine;
using UnityEngine.EventSystems;

public class CardScreenChangeTab : MonoBehaviour, IPointerClickHandler
{
	[SerializeField] int _id;
	[SerializeField] CardsScreenManager _manager;

	public void OnPointerClick(PointerEventData eventData)
	{
		_manager.ChangeTab(_id);
	}
} 
