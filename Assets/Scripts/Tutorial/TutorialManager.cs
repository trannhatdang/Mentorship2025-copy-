using System;
using System.Collections.Generic;
using System.Linq;
using CustomObjectPool;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class TutorialManager : GameManager
{
    [Header("Tutorial")]
    [SerializeField] TutorialCardContainer _cardContainer;
    [SerializeField] TutorialNode _currNode;

    protected override async void OnTurnStart()
    {
        _playableListInfor.GetNextPlayable().BeginTurn();
	if(_playableListInfor.GetCurrentPlayable() is Player)
	{
		_currNode = await _currNode.StartTutorialNode();
	}

        // Check if the current playable is the start of a total turn.
        if (_totalTurnMark == _playableListInfor.GetPlayableIndex(_playableListInfor.GetCurrentPlayable()))
        {
            _onRoundStartEventChannelSO.RaiseEvent();
        }
    }

    public EnemyBase GetEnemy()
    {
	return _playableListInfor.enemy;
    }

    public Player GetPlayer()
    {
	return _playableListInfor.player;
    }
}
