using UnityEngine;
using TMPro;

public class TooltipManager : MonoBehaviour
{
	[SerializeField] TMP_Text _tooltipText;

	public void RaiseTooltip(Vector2 pos, string message)
	{
		gameObject.SetActive(true);
		transform.position = (Vector3)pos;
		_tooltipText.text = message;
	}

	public void StopTooltip()
	{
		gameObject.SetActive(false);
	}
}
