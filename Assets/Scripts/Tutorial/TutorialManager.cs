using System;
using System.Collections.Generic;
using System.Linq;
using CustomObjectPool;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class TutorialManager : GameManager
{
    [Header("Tutorial")]
    [SerializeField] CardContainer _cardContainer;
    [SerializeField] TutorialNode _currNode;
    [SerializeField] CombatCardDeckSO _activeDeck;
    [SerializeField] CombatCardDeckSO _tutorialDeck;
    [SerializeField] CombatCardDeckSO _beginnerDeck;

    protected override async void Start()
    {
	base.Start();
	_activeDeck.Copy(_tutorialDeck);
    }

    protected override async void OnTurnStart()
    {
	if(_playableListInfor.GetCurrentPlayable() is EnemyBase) //last turn was enemy -> current turn is player's
	{
		_currNode = await _currNode.StartTutorialNode();
	}
        _playableListInfor.GetNextPlayable().BeginTurn();

        // Check if the current playable is the start of a total turn.
        if (_totalTurnMark == _playableListInfor.GetPlayableIndex(_playableListInfor.GetCurrentPlayable()))
        {
            _onRoundStartEventChannelSO.RaiseEvent();
        }
    }

    protected override async void EndGame(bool val)
    {
	base.EndGame(val);
	_activeDeck.Copy(_beginnerDeck);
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
