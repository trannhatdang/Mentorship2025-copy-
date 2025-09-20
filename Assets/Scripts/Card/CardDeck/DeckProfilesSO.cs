using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "AllCardsSO", menuName = "Card/DeckProfilesSO")]
public class DeckProfilesSO : ScriptableObject
{
	[SerializeField] ActiveCardDeckSO _activeDeck;
	[SerializeField] ActiveMenuDeckSO _menuDeck;
	[SerializeField] List<CombatCardDeckSO> _deckProfiles;
	public int PlayerCurrentDeck {get; private set;} = 0;
	public int PlayerViewingDeck {get; private set;} = 0;

	void OnEnable()
	{
		PlayerCurrentDeck = 0;
		PlayerViewingDeck = 0;
		_activeDeck.SetRefDeck(_deckProfiles[0]);
		_menuDeck.SetRefDeck(_deckProfiles[0]);
	}
	public void ChangeViewingDeck(int deckID)
	{
		if(deckID < 0 | deckID >= _deckProfiles.Count)
		{
			return;
		}
		//_activeDeck.Copy(_deckProfiles[deckID]);

		_menuDeck.SetRefDeck(_deckProfiles[deckID]);
		PlayerViewingDeck = deckID;
	}

	public void ConfirmDeck()
	{
		Debug.Log("Player Current Deck: " + PlayerCurrentDeck);
		if(_menuDeck.ConfirmDeck());
		{
			PlayerCurrentDeck = PlayerViewingDeck;
		}
	}
}
