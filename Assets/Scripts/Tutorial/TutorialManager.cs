using System;
using System.Collections.Generic;
using System.Linq;
using CustomObjectPool;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class TutorialManager : MonoBehaviour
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

    [Header("Tutorial")]
    [SerializeField] CardContainerTutorial _cardContainer;
    [SerializeField] TutorialNode _currNode;
    [SerializeField] DialogueSO _wrongCardConvo;
    [SerializeField] DialogueSO _toomanytimeswrongcardConvo;
    [SerializeField] List<int> _defaultCards;
    private int _wrongCardCount = 0;
    public static TutorialManager instance {get; private set;}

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
    void Awake()
    {
	if(instance && instance != this)
	{
		Destroy(this.gameObject);
	}
	else
	{
		instance = this;
	}
    }
    private async void Start()
    {
        await UniTask.Delay(1000); // Delay 1s for setup combat.
	//Reorder so that playa always goes first
	_playableListInfor.SetCurrentPlayableIndex(_playableListInfor.enemy);
	await DialogManager.instance.RequestPlayDialogue();
        _startGameEventSO.RaiseEvent();
    }

    #region Turn State
    private async void OnTurnStart()
    {
	await DialogManager.instance.RequestPlayDialogue();
        _playableListInfor.GetNextPlayable().BeginTurn();

        // Check if the current playable is the start of a total turn.
        if (_totalTurnMark == _playableListInfor.GetPlayableIndex(_playableListInfor.GetCurrentPlayable()))
        {
            _startTotalTurnEventSO.RaiseEvent();
        }
	if(_playableListInfor.GetCurrentPlayable() is Player && _currNode)
	{
		_currNode = await _currNode.StartTutorialNode();
	}
	else if(!_currNode)
	{
		foreach(var card in _defaultCards)
		{
			SetCard(card);
		}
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
    private async void EndGame(bool val)
    {
        // Handle game end logic, such as displaying win/lose UI.
	await DialogManager.instance.RequestPlayDialogue();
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

    //TUTORIAL GETTERS & SETTERS
    public EnemyBase GetEnemy()
    {
	return _playableListInfor.enemy;
    }

    public Player GetPlayer()
    {
	return _playableListInfor.player;
    }

    public void SetCard(int idx)
    {
	_cardContainer.ActivateSpecificCard(idx);
    }

    public void SendTNCardInterrupt()
    {
	_currNode.Interrupt(InterruptTN.CARDS);
    }

    public void SetCardUninteractable(int idx)
    {
	_cardContainer.SetCardUninteractable(idx);
    }

    public async void WrongCardConvo()
    {
	if(_wrongCardCount < 4)
	{
		await DialogManager.instance.RequestPlayDialogue(_wrongCardConvo);
		_wrongCardCount++;
		return;
	}

	DialogManager.instance.RequestPlayDialogue(_toomanytimeswrongcardConvo);
    }
}
