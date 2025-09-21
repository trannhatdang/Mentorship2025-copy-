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
    [SerializeField] GameObject _drawButton;
    protected override void Start()
    {
        _startGameEventSO.RaiseEvent();
    }
    protected override async void OnTurnStart()
    {
        IPlayable playable = _playableListInfor.GetNextPlayable();

        // Check if the current playable is the start of a total turn.
        if (_totalTurnMark == _playableListInfor.GetPlayableIndex(_playableListInfor.GetCurrentPlayable()))
        {
            _onRoundStartEventChannelSO.RaiseEvent();
        }
        playable.BeginTurn();

        if (_playableListInfor.GetCurrentPlayable() is Player && _currNode)
        {
            _currNode = await _currNode.StartTutorialNode();
        }
    }

    public void SetEnd(bool val)
    {
	    _drawButton.SetActive(val);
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
