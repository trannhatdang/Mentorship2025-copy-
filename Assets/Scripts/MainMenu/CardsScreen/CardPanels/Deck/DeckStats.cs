using UnityEngine;
using TMPro;

public class DeckStats : MonoBehaviour
{
	[SerializeField] DeckProfilesSO _deckProfiles;
	[SerializeField] VoidEventChannelSO _menuDeckChanged;

	[SerializeField] TMP_Text _statsText;

	void OnEnable()
	{
		_deckProfiles.ViewingDeckChanged += updateText;
		_menuDeckChanged.EventChannel += updateText;
		updateText();
	}

	void OnDisable()
	{
		_deckProfiles.ViewingDeckChanged -= updateText;
		_menuDeckChanged.EventChannel -= updateText;
	}

	void updateText()
	{
		int currCount = _deckProfiles.GetViewingDeckCount();
		int minCards = CombatCardDeckSO.MinCardsInDeck;
		int maxCards = CombatCardDeckSO.MaxCardsInDeck;


		_statsText.text = currCount.ToString();
		_statsText.color = Color.white; 	
		if(currCount < minCards)
		{
			_statsText.color = Color.red; 
		}

		_statsText.UpdateVertexData(TMP_VertexDataUpdateFlags.All);
	}
}
