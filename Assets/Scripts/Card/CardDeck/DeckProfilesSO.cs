using UnityEngine;
using System.Collections.Generic;


[CreateAssetMenu(fileName = "AllCardsSO", menuName = "Card/DeckProfilesSO")]
public class DeckProfilesSO : ScriptableObject
{
	[SerializeField] CombatCardDeckSO _activeDeck;
	[SerializeField] List<CombatCardDeckSO> _deckProfiles;
	[SerializeField] public int PlayerCurrentDeck {get; private set;} = 0;

	void OnEnable()
	{
		PlayerCurrentDeck = 0;
	}
	public void ChangeDeck(int deckID)
	{
		if(deckID < 0 | deckID >= _deckProfiles.Count)
		{
			return;
		}
		_activeDeck.Copy(_deckProfiles[deckID]);
		PlayerCurrentDeck = deckID;
	}
}
