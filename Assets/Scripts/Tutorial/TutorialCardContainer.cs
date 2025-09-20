using UnityEngine;
using Cysharp.Threading.Tasks;

public class TutorialCardContainer : CardContainer
{
	[SerializeField] CombatCardDeckSO _beginnerDeck;
	[SerializeField] CombatCardDeckSO _tutorialDeck;
	[SerializeField] VoidEventChannelSO _endGameEvent;
	public int DrawCount = 1;
	protected override void OnEnable()
	{
		base.OnEnable();
		_endGameEvent.EventChannel += onEndGame;
	}
	protected override void OnDisable()
	{
		base.OnDisable();
		_endGameEvent.EventChannel -= onEndGame;

	}
	protected override async void Awake()
	{
		_activeDeck.SetRefDeck(_tutorialDeck);
		InitDeck();
	}
	protected override async void InitHandCards()
	{

	}

	protected override async void OnPlayerBeginTurn()
	{
		ActivateCardsInHand(true);
		for(int i = 0; i < DrawCount; ++i)
		{
			await DrawCard();
		}
	}

	void onEndGame()
	{
		_activeDeck.SetRefDeck(_beginnerDeck);
	}

	public void SetBeginnerDeck()
	{
		onEndGame();
	}
}
