using UnityEngine;
using UnityEngine.EventSystems;

public class ActiveDeckShim : MonoBehaviour, IPointerClickHandler
{
	[SerializeField] private CardInfo _cardInfo;

	public void OnPointerClick(PointerEventData eventData)
	{
		_cardInfo.SetLock(false);
	}
}
