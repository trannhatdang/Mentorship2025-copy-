using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class CardFloatUpUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    //
    //
    private Vector3 _position;
    void Start()
    {
	_position = this.gameObject.transform.position;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
	    this.gameObject.transform.DOMoveY(_position.y + 100, .25f);

    }
    public void OnPointerExit(PointerEventData eventData)
    {
	    this.gameObject.transform.DOMoveY(_position.y, .25f);

    }
}
