using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Playable List")]
    [SerializeField] private PlayableListInforSO _playableListInfor;

    [Header("Turn APIs")]
    /*
    - Ref in CharacterBase.
    - Used to call BeginTurn method of Playable.
    */
    [SerializeField] private VoidEventChannelSO _turnStartEventSO;

    /*
    - Ref in CharacterBase.
    - Playable will raise this event when ending its turn.
    */
    [SerializeField] private VoidEventChannelSO _turnEndEventSO;


    [Header("Game State Events")]
    /*
    - Ref in 
    - Used to start the game -> raise turnStartEventSO.
    */
    [SerializeField] private VoidEventChannelSO _startGameEventSO;

    /*
    - Ref in
    - Used to end the game -> display win/lose UI.
    */
    [SerializeField] private VoidEventChannelSO _endGameEventSO;

    private void OnEnable()
    {
        _turnEndEventSO.EventChannel += OnTurnEnd;
        _turnStartEventSO.EventChannel += OnTurnStart;
        _startGameEventSO.EventChannel += StartGame;
        _endGameEventSO.EventChannel += EndGame;
    }

    private void OnDisable()
    {
        _turnEndEventSO.EventChannel -= OnTurnEnd;
        _turnStartEventSO.EventChannel -= OnTurnStart;
        _startGameEventSO.EventChannel -= StartGame;
        _endGameEventSO.EventChannel -= EndGame;
    }

    private void Start() {
        _startGameEventSO.RaiseEvent();
    }

    private void OnTurnStart()
    {
        _playableListInfor.GetNextPlayable().BeginTurn();
    }
    private void OnTurnEnd()
    {
        // Handle damage, hp, emotion effects, etc.
    }
    private void StartGame()
    {
        _startGameEventSO.RaiseEvent();
    }
    private void EndGame()
    {
        // Handle game end logic, such as displaying win/lose UI.
    }
}
