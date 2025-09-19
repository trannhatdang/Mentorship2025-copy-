using UnityEngine;
using UnityEngine.EventSystems;

public class GrabbyPointerChange : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField] Texture2D _pointy;
	[SerializeField] Texture2D _grabby;
	public void OnPointerEnter(PointerEventData eventData)
	{
		Cursor.SetCursor(_grabby, Vector2.zero, CursorMode.Auto);
		Debug.Log("entered");
	}
	public void OnPointerExit(PointerEventData eventData)
	{
		Cursor.SetCursor(_pointy, Vector2.zero, CursorMode.Auto);
	}
}
