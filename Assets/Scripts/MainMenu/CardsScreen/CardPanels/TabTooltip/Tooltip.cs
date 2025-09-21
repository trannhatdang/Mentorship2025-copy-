using UnityEngine;
using UnityEngine.EventSystems;

public class Tooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
{
	[SerializeField] string message = "";
	[SerializeField] TooltipManager _manager;

	public void OnPointerEnter(PointerEventData eventData)
	{
		//_manager.RaiseTooltip(eventData.position + new Vector2(0, 50), message);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_manager.StopTooltip();
	}

	public void OnPointerMove(PointerEventData eventData)
	{
		_manager.RaiseTooltip(eventData.position + new Vector2(0, 30), message);
	}
}
