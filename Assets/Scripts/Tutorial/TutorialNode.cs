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
	[SerializeField] TutorialNode _next;
	[SerializeField] EmotionState _enemyEmotionThisTurn;
	[SerializeField] List<int> _cardsToSet;
	[SerializeField] List<int> _cardsUninteractable;
	[SerializeField] List<DialogueSO> _dialogueToPlay;
	[SerializeField] bool _immediatelyStartNextNode;
	[SerializeField] int _playerFPThisTurn = 0;

	private InterruptTN _currInt = InterruptTN.NONE;
	private PlayerTutorial _player;
	private EnemyTutorial _enemy;

	public async UniTask<TutorialNode> StartTutorialNode()
	{
		if(!_player)
		{
			_player = TutorialManager.instance.GetPlayer() as PlayerTutorial;
		}

		if(!_enemy)
		{
			_enemy = TutorialManager.instance.GetEnemy() as EnemyTutorial;
		}
		this.gameObject.SetActive(true);
		foreach(int idx in _cardsToSet)
		{
			TutorialManager.instance.SetCard(idx);
		}
		foreach(int idx in _cardsUninteractable)
		{
			TutorialManager.instance.SetCardUninteractable(idx);
		}
		EmotionPointSO _emotionPointSO = _player.GetEmotionPointSO();
		_emotionPointSO.playerFPInforSO.OnChangeFPEvent(_playerFPThisTurn);
		_emotionPointSO.playerFPInforSO.OnEndChangeFPEvent?.Invoke();

		TutorialManager.instance.GetEnemy().GetEmotionHandler().ChangeEmotion(_enemyEmotionThisTurn);
		foreach(var _dialogue in _dialogueToPlay)
		{
			await DialogManager.instance.RequestPlayDialogue(_dialogue);
			if(_dialogue.InterruptTNType != InterruptTN.NONE) 
			{
				await AwaitTNInterrupt(_dialogue.InterruptTNType);
			}
		}
		this.gameObject.SetActive(false);
		TutorialNode ret = _next;

		if(_immediatelyStartNextNode)
		{
			ret = await _next.StartTutorialNode();
		}
		return ret;
	}

	async UniTask AwaitTNInterrupt(InterruptTN _interrupt)
	{
		while(_currInt != _interrupt)
		{
			await UniTask.NextFrame();
		}
	}

	public void Interrupt(InterruptTN _interrupt)
	{
		_currInt = _interrupt;
	}
}
