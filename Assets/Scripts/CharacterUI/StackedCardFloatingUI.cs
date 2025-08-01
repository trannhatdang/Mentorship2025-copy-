using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

public class StackedCardFloatingUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private RectTransform _rt;
    private Transform _tr;
    private LayoutElement _le;
    private Vector2 _originalSize;
    private Vector2 _originalPos;
    void Start()
    {
	_rt = GetComponent<RectTransform>();
	_tr = GetComponent<Transform>();
	_le = GetComponent<LayoutElement>();
	_originalSize = _rt.sizeDelta;
	_originalPos = _tr.position;
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
	Vector2 Size = _originalSize;
	Size.x *= 1.5f;
	Size.y *= 1.3f;
	_le.DOPreferredSize(Size, 0.25f);
	//DOTween.To(() => _rt.sizeDelta, x => _rt.sizeDelta = x, Size, 1);
	//_rt.DOAnchorPosX(173, 1);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
	//DOTween.To(() => _rt.sizeDelta, x => _rt.sizeDelta = x, _originalSize, 1);
	//_rt.DOAnchorPosX(113, 1);
	_le.DOPreferredSize(_originalSize, 0.25f);
    }
}
