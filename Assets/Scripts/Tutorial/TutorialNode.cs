using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using Cysharp.Threading.Tasks;

public enum InterruptTN 
{
	NONE, CARDS, ENDTURN, GETHIT
}
public class TutorialNode : MonoBehaviour
{
	[SerializeField] TutorialManager _manager;
	[SerializeField] TutorialNode _next;
	[SerializeField] TutorialCardContainer _cardContainer;
	[SerializeField] CombatCardDeckSO _activeDeck;
	[SerializeField] List<DialogueSO> _dialogueToPlay;
	[SerializeField] bool _immediatelyStartNextNode = false;
	[SerializeField] bool _enableEndTurnThisNode = false;
	[SerializeField] int _playerFPThisTurn = 0;
	[SerializeField] int _nextNodeDrawCount;

	[SerializeField] InterruptTNEventChannelSO _onInterruptTN;

	private InterruptTN _currInt = InterruptTN.NONE;
	private PlayerTutorial _player;

	public async UniTask<TutorialNode> StartTutorialNode()
	{
		if(!_player)
		{
			_player = _manager.GetPlayer() as PlayerTutorial;
		}

		if(_enableEndTurnThisNode)
		{
			_manager.EnableEnd();
		}

		this.gameObject.SetActive(true);
		EmotionPointSO _emotionPointSO = _player.GetEmotionPointSO();
		_emotionPointSO.playerFPInforSO.OnChangeFPEvent(_playerFPThisTurn - _emotionPointSO.playerFPInforSO.currentFP);
		_emotionPointSO.playerFPInforSO.OnEndChangeFPEvent?.Invoke();

		foreach(var _dialogue in _dialogueToPlay)
		{
			await DialogManager.instance.RequestPlayDialogue(_dialogue);
			await AwaitTNInterrupt(_dialogue.InterruptTNType);
		}
		this.gameObject.SetActive(false);
		TutorialNode ret = _next;

		if(_immediatelyStartNextNode)
		{
			ret = await _next.StartTutorialNode();
		}
		else
		{
			_cardContainer.DrawCount = _nextNodeDrawCount; 
		}
		return ret;
	}

	async UniTask AwaitTNInterrupt(InterruptTN _interrupt)
	{
		if(_interrupt == InterruptTN.NONE)
		{
			return;
		}

		_onInterruptTN.EventChannel += Interrupt;
		while(_currInt != _interrupt)
		{
			await UniTask.NextFrame();
		}
		_onInterruptTN.EventChannel -= Interrupt;
	}

	void Interrupt(InterruptTN _interrupt)
	{
		_currInt = _interrupt;
	}
}
