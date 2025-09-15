using UnityEngine;
using System.Collections.Generic;


[CreateAssetMenu(fileName = "AllCardsSO", menuName = "Card/DeckProfilesSO")]
public class DeckProfilesSO : ScriptableObject
{
	[SerializeField] CombatCardDeckSO _activeDeck;
	[SerializeField] List<CombatCardDeckSO> _deckProfiles;

	public void ChangeDeck(int deckID)
	{
		_activeDeck.Copy(_deckProfiles[deckID]);
	}
}
