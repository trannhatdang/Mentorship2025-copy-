using System;
using System.Linq;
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
    [SerializeField] protected VoidEventChannelSO _onRoundStartEventChannelSO;
    [SerializeField] protected VoidEventChannelSO _onRoundEndEventChannelSO;

    // Ref in RoundCounterUI.
    [SerializeField] private IntEventChannelSO _onRoundChangeEventSO;
    protected int _currentTotalTurn = 0;

    // Used to track when starting a new total turn.
    protected int _totalTurnMark = -1;

    public static bool ENDGAME = false;

    [Header("Game State Events")]
    /*
    - Ref in 
    - Used to start the game -> raise turnStartEventSO.
    */
    [SerializeField] protected VoidEventChannelSO _startGameEventSO;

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
    [SerializeField] private CardStageHoldSO _cardStageHoldSO;
    [Header("Player Current Cards")]
    [SerializeField] private InventorySO _playerCurrentCards;
    [SerializeField] private AllCardsSO _allCards;


    private CardBase _cardReward;
    private GameObject _cardRewardObj;
    protected virtual void Awake()
    {
        ENDGAME = false;
        int randomCard = UnityEngine.Random.Range(0, _cardStageHoldSO.cardHoldList.Count());
        _cardRewardObj = Instantiate(_cardStageHoldSO.cardHoldList[randomCard]);
        _cardRewardObj.SetActive(false);
        _cardReward = _cardRewardObj.GetComponent<CardBase>();
    }
    private void OnEnable()
    {
        _turnEndEventSO.EventChannel += OnTurnEnd;
        _turnStartEventSO.EventChannel += OnTurnStart;
        _startGameEventSO.EventChannel += StartGame;
        _endGameEventSO.EventChannel += EndGame;
        _onRoundStartEventChannelSO.EventChannel += IncreaseRound;
    }

    private void OnDisable()
    {
        _turnEndEventSO.EventChannel -= OnTurnEnd;
        _turnStartEventSO.EventChannel -= OnTurnStart;
        _startGameEventSO.EventChannel -= StartGame;
        _endGameEventSO.EventChannel -= EndGame;
        _onRoundStartEventChannelSO.EventChannel -= IncreaseRound;

        // ObjectPoolManager.ClearAllPools();
    }
    private void OnDestroy()
    {

    }
    protected virtual async void Start()
    {
        await UniTask.Delay(500); // Delay 1s for setup combat.
        _startGameEventSO.RaiseEvent();
    }

    #region Turn State
    protected virtual void OnTurnStart()
    {
        IPlayable playable = _playableListInfor.GetNextPlayable();

        // Check if the current playable is the start of a total turn.
        if (_totalTurnMark == _playableListInfor.GetPlayableIndex(_playableListInfor.GetCurrentPlayable()))
        {
            _onRoundStartEventChannelSO.RaiseEvent();
        }

        playable.BeginTurn();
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
	_playableListInfor.SetCurrentPlayableIndex(_playableListInfor.enemy);
        // Start a new round.
        _onRoundStartEventChannelSO.RaiseEvent();

        // Get next playable and begin its turn.
        _turnStartEventSO.RaiseEvent();

        // Mark the current playable index as the start of the total turn.
        _totalTurnMark = _playableListInfor.GetPlayableIndex(_playableListInfor.GetCurrentPlayable());

        // if the stage slot monster is not the same as the card stage held, log a warning to fix
        if (_stageSlotInfoSO != _cardStageHoldSO.cardStageHoldSlot)
        {
            Debug.LogWarning("<GameManager.cs>: RECOMMEND FIX: Stage slot monster is not the same as the card stage held.");
        }
    }
    /*
    Handle the end game logic, firing from gameEndEventSO.
    @param bool val: True if the player won, false if lose.
    */
    protected virtual void EndGame(bool val)
    {
        ENDGAME = true;
        // Handle game end logic, such as displaying win/lose UI.
        _currentTotalTurn = 0;
        if (val)
        {
            _insightSO.currentInsight += _stageSlotInfoSO.winReceivePoint;
            // Unlock one card from the card stage hold
            if (_cardStageHoldSO.cardHoldList.Length <= 0)
            {
                Debug.LogWarning("<GameManager.cs>: No cards left to unlock in the card stage hold.");
                return;
            }

            
            // _cardStageHoldSO.cardHoldList = _cardStageHoldSO.cardHoldList[1..];
            RewardEvent.RaiseEvent(_cardRewardObj, true);
            _playerCurrentCards.AddCard(_allCards.GetCard(_cardReward));
        }
        else
        {
            _insightSO.currentInsight += _stageSlotInfoSO.loseReceivePoint;
        }
    }
    #endregion

    private void IncreaseRound()
    {
        _currentTotalTurn++;
        
        // Update UI.
        _onRoundChangeEventSO.RaiseEvent(_currentTotalTurn);
    }
}
