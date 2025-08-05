using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PassiveUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
	private GameObject _child;
	[SerializeField] string _name = "";

	[SerializeField] PassiveText _text;

	public string PassiveName
	{
		get {return _name;}
		private set {_name = value;}
	}
	void Start()
	{
		_child = GetComponentsInChildren<Transform>(true)[1].gameObject;
	}
	public void OnPointerEnter(PointerEventData eventData)
	{
		_child.SetActive(true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_child.SetActive(false);
	}

	public void SetActive(bool val, int counter)
	{
		this.gameObject.SetActive(val);
		_text.SetCounter(counter);
	}
}
