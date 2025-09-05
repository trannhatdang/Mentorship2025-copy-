using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine.UI;

public class CardInventory : MonoBehaviour
{
	[SerializeField] List<CardListRow> _rows = new List<CardListRow>();
	[SerializeField] CardsListSO _cardsList;
	[SerializeField] GameObject _rowPrefab;
	[SerializeField] GameObject _scrollbar;
	[SerializeField] ScrollRect _scrollRect;
	RectTransform _recttransform;
	bool _firstBoundaryOpen = false;
	
	void Start()
	{
		_firstBoundaryOpen = false;
		_recttransform = (transform as RectTransform);
		List<CardInfoSO> _cards = _cardsList.GetCards();
		List<Transform> _childrenTransform = GetComponentsInChildren<Transform>().ToList();

		foreach(var childtransform in _childrenTransform)
		{
			if(childtransform.parent == this.transform)
			{
				_rows.Add(childtransform.gameObject.GetComponent<CardListRow>());
			}
		}
		CheckBoundaries();

		int _currRow = 0;
		foreach(var card in _cards)
		{
			if(_rows[_currRow].IsFull())
			{
				_currRow++;
				if(_currRow >= _rows.Count())
				{
					_rows.Add(Instantiate(_rowPrefab, transform.position, Quaternion.identity, this.transform).GetComponent<CardListRow>());
					CheckBoundaries();
				}
			}

			_rows[_currRow].AddCard(card);
		}
	}

	void CheckBoundaries()
	{
		RectTransform _lastChildRect = (_rows[_rows.Count-1].transform as RectTransform);
		if(_recttransform.sizeDelta.y < ((_lastChildRect.sizeDelta.y) * _rows.Count))
		{
			Debug.Log(_recttransform.sizeDelta.y);
			Debug.Log(_lastChildRect.sizeDelta.y);
			_recttransform.sizeDelta = new Vector2(_recttransform.sizeDelta.x, (_lastChildRect.sizeDelta.y) * _rows.Count + 100);
			//_recttransform.DOSizeDelta(_recttransform.sizeDelta + new Vector2(0, _lastChildRect.sizeDelta.y * 1.2f), 0f).OnComplete(DebugCallback);
		}

		if(!_firstBoundaryOpen)
		{
			_firstBoundaryOpen = true;
			_scrollRect.enabled = true;
			_scrollbar.SetActive(true);
		}

	}

	void DebugCallback()
	{
		Debug.Log("incallback");
		Debug.Log(_recttransform.sizeDelta.y);
	}
}
