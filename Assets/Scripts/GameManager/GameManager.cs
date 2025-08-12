using System;
using CustomObjectPool;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Playable List")]
    [SerializeField] public PlayableListInforSO _playableListInfor;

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

    // Ref in TurnCounterUI.
    [SerializeField] private IntEventChannelSO _onTotalTurnChangeEventSO;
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
    [SerializeField] private BoolEventChannelSO _endGameEventSO;

    [Header("Insight")]
    [SerializeField] private InsightSO _insightSO;

    [Tooltip("This property is depend on each stage.")]
    [Header("Stage Info")]
    [SerializeField] private StageSlotInfoSO _stageSlotInfoSO;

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

        // ObjectPoolManager.ClearAllPools();
    }
    private void OnDestroy()
    {

    }
    private async void Start()
    {
        await UniTask.Delay(1000); // Delay 1s for setup combat.
        _startGameEventSO.RaiseEvent();
    }

    #region Turn State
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
    #endregion

    #region Game State
    private void StartGame()
    {
        // Start a new total turn.
        _startTotalTurnEventSO.RaiseEvent();

        // Get next playable and begin its turn.
        _turnStartEventSO.RaiseEvent();

        // Mark the current playable index as the start of the total turn.
        _totalTurnMark = _playableListInfor.GetPlayableIndex(_playableListInfor.GetCurrentPlayable());
    }
    private void EndGame(bool val)
    {
        // Handle game end logic, such as displaying win/lose UI.
        _currentTotalTurn = 0;
        if (val)
        {
            _insightSO.currentInsight += _stageSlotInfoSO.winReceivePoint;
        }
        else
        {
            _insightSO.currentInsight += _stageSlotInfoSO.loseReceivePoint;
        }
    }
    #endregion

    private void IncreaseTotalTurn()
    {
        _currentTotalTurn++;
        _onTotalTurnChangeEventSO.RaiseEvent(_currentTotalTurn);
    }
}
