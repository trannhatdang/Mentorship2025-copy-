using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Playable List")]
    [SerializeField] private PlayableListInforSO _playableListInfor;
    [SerializeField] private CharacterBase _player, _enemy;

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

    /*
    - A total turn means both player and enemy have finished their turns.
    */
    // Ref in JoyEmotion.
    [SerializeField] private VoidEventChannelSO _startTotalTurnEventSO;
    [SerializeField] private VoidEventChannelSO _endTotalTurnEventSO;
    private int _currentTotalTurn = 0;

    // Used to track when starting a new total turn.
    private int _totalTurnMark = -1;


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

    private void Awake()
    {
        _playableListInfor.RegisterPlayable(_player);
        _playableListInfor.RegisterPlayable(_enemy);

        _player.OnAttackEvent += _enemy.GetHit;
        _enemy.OnAttackEvent += _player.GetHit;
    }
    private void Destroy()
    {
        _playableListInfor.UnregisterPlayable(_player);
        _playableListInfor.UnregisterPlayable(_enemy);
    }

    private void OnEnable()
    {
        _turnEndEventSO.EventChannel += OnTurnEnd;
        _turnStartEventSO.EventChannel += OnTurnStart;
        _startGameEventSO.EventChannel += StartGame;
        _endGameEventSO.EventChannel += EndGame;
        _startTotalTurnEventSO.EventChannel += IncreaseTotalTurn;
    }

    private void OnDisable()
    {
        _turnEndEventSO.EventChannel -= OnTurnEnd;
        _turnStartEventSO.EventChannel -= OnTurnStart;
        _startGameEventSO.EventChannel -= StartGame;
        _endGameEventSO.EventChannel -= EndGame;
        _startTotalTurnEventSO.EventChannel -= IncreaseTotalTurn;
    }

    private void Start()
    {
        _startGameEventSO.RaiseEvent();
    }

    private void OnTurnStart()
    {
        _playableListInfor.GetNextPlayable().BeginTurn();

        // Check if the current playable is the start of a total turn.
        if (_totalTurnMark == _playableListInfor.GetPlayableIndex(_playableListInfor.GetCurrentPlayable()))
        {
            _startTotalTurnEventSO.RaiseEvent();
        }
    }
    private void OnTurnEnd()
    {
        // Handle damage, hp, emotion effects, etc.
        _turnStartEventSO.RaiseEvent();
    }
    private void StartGame()
    {
        // Start a new total turn.
        _startTotalTurnEventSO.RaiseEvent();

        // Get next playable and begin its turn.
        _turnStartEventSO.RaiseEvent();

        // Mark the current playable index as the start of the total turn.
        _totalTurnMark = _playableListInfor.GetPlayableIndex(_playableListInfor.GetCurrentPlayable());
    }
    private void EndGame()
    {
        // Handle game end logic, such as displaying win/lose UI.
        _currentTotalTurn = 0;
    }
    private void IncreaseTotalTurn()
    {
        _currentTotalTurn++;
    }
}
