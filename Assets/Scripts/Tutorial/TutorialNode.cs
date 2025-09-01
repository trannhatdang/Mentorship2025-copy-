using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using Cysharp.Threading.Tasks;

public enum InterruptTN 
{
	NONE, ATTACK, CARDS, ENDTURN, GETHIT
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
	public async UniTask<TutorialNode> StartTutorialNode()
	{
		await UniTask.Delay(300);
		this.gameObject.SetActive(true);
		foreach(int idx in _cardsToSet)
		{
			TutorialManager.instance.SetCard(idx);
		}
		foreach(int idx in _cardsUninteractable)
		{
			TutorialManager.instance.SetCardUninteractable(idx);
		}
		if(_playerFPThisTurn > 0)
		{
			(TutorialManager.instance.GetPlayer() as PlayerTutorial).GetEmotionPointSO().playerFPInforSO.currentFP = _playerFPThisTurn;
		}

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
