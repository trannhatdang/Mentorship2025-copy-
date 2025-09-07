using UnityEngine;
using UnityEngine.EventSystems;

public class Clickout : MonoBehaviour, IPointerClickHandler
{
	[SerializeField] GameObject _mainObject;

	public void OnPointerClick(PointerEventData eventData)
	{
		_mainObject.SetActive(false);
	}
}
