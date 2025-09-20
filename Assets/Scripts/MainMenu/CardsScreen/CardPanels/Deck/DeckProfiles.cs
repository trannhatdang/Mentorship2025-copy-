using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

public class DeckProfiles : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
	private bool _chosen;
	private int _id = -1;
	private RectTransform _rectTransform;
	private Vector3 _originalPosition;
	[SerializeField] ChangeActiveDeckProfileManager _manager;
	[SerializeField] VoidEventChannelSO _changeDeckProfile;
	void OnEnable()
	{
		_changeDeckProfile.EventChannel += onChangeDeck;
	}

	void OnDisable()
	{
		_changeDeckProfile.EventChannel -= onChangeDeck;
	}

	public void Init(ChangeActiveDeckProfileManager in_manager, int in_id, bool chosen = false)
	{
		_manager = in_manager;
		_id = in_id;

		_rectTransform = transform as RectTransform;
		_originalPosition = _rectTransform.localPosition;

		ResetPosition(chosen);
	}

	public void ResetPosition(bool chosen = false)
	{
		_chosen = chosen;
		if(chosen)
		{
			_rectTransform.localPosition = (_rectTransform.localPosition + new Vector3(0, 20, 0));
		}
		else
		{
			_rectTransform.localPosition = _originalPosition;
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if(_chosen) 
		{
			return;
		}

		_rectTransform.DOLocalMove(_originalPosition + new Vector3(0, 20, 0), .25f).SetEase(Ease.InQuad);
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if(_chosen)
		{
			return;
		}
		_changeDeckProfile.RaiseEvent();
		_chosen = true;
		_manager.ChangeViewingDeck(_id);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if(_chosen) 
		{
			return;
		}
		_rectTransform.DOLocalMove(_originalPosition, .25f);
	}

	void onChangeDeck()
	{
		if(!_chosen)
		{
			return;
		}

		_chosen = false;
		_rectTransform.DOLocalMove(_originalPosition, .25f);
	}
} 
