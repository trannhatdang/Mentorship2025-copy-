using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Cysharp.Threading.Tasks;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class TutorialNode : MonoBehaviour
{
	[SerializeField] private TutorialNode _next;
	[SerializeField] private TutorialManager _manager;
	[SerializeField] private EmotionState _enemyEmotionThisTurn;
	[Header("Passive Emotion Change Percentages")]
	[SerializeField] private float _angerHit = 0f;
	[SerializeField] private float _joyDodge = 0f;
	[SerializeField] private float _sorrowLowHP = 0f;
	[SerializeField] private float _fearFacedAnger = 0f;
	private bool _started = false;
	private int _currPage = 0;
	private List<int> _cardsToSet = new List<int>();
	private List<Transform> _pages = new List<Transform>();

	void Start()
	{
		Transform[] _tempList = GetComponentsInChildren<Transform>(true);

		foreach(var _tfm in _tempList)
		{
			if(_tfm.parent == this.gameObject.transform)
			{
				_pages.Add(_tfm);
			}
		}
	}

	void OnEnable()
	{
		// EmotionManager.AngerHitPercent = _angerHit;
		// EmotionManager.SorrowLowHPPercent = _sorrowLowHP;
		// EmotionManager.FearFacedAngerPercent = _fearFacedAnger;
		// EmotionManager.JoyDodgePercent = _joyDodge;
	}

	void FixedUpdate()
	{
		if(!_started || !_manager) return;
	}
	
	public async UniTask<TutorialNode> StartTutorialNode()
	{
		if(!_manager) return _next;

		await DialogManager.instance.Play();
		
		_started = true;
		foreach(int idx in _cardsToSet)
		{
			_manager.SetCard(idx);
		}
		return _next;
	}

	public void NextPage()
	{
		if(!this.gameObject.activeSelf) return;
		if(_currPage < 0) return;

		_pages[_currPage++].gameObject.SetActive(false);
		if(_currPage < _pages.Count())
		{
			_pages[_currPage].gameObject.SetActive(true);
		}
	}

	public void SetTutorialManager(TutorialManager _manager)
	{
		this._manager = _manager;
	}
}
