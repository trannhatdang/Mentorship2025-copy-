using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;

public class MainCardsScript : MonoBehaviour
{
	[SerializeField] List<CardInfoSO> _cards = new List<CardInfoSO>();
	[SerializeField] List<GameObject> _rows = new List<GameObject>();
	RectTransform _recttransform;
	
	int _numCards = 0;
	void Start()
	{
		_recttransform = (transform as RectTransform);
		_numCards = _cards.Count;

		List<Transform> ChildrenTransform = GetComponentsInChildren<Transform>().ToList();

		foreach(var childtransform in ChildrenTransform)
		{
			if(childtransform.parent == this.transform)
			{
				_rows.Add(childtransform.gameObject);
			}
		}
		CheckBoundaries();
	}

	void CheckBoundaries()
	{
		Vector2 _bottomPos = _recttransform.anchoredPosition + new Vector2(0, _recttransform.sizeDelta.y);

		RectTransform _lastChildRect = (_rows[_rows.Count-1].transform as RectTransform);
		if(_lastChildRect.anchoredPosition.y + _lastChildRect.sizeDelta.y > _bottomPos.y)
		{
			_recttransform.DOSizeDelta(_recttransform.sizeDelta + new Vector2(0, _lastChildRect.sizeDelta.y), 1f);
		}
	}
}
