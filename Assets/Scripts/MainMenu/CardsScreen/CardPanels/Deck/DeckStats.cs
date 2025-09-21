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
		_statsText.text = _statsText.text + "/" + maxCards.ToString();

		_statsText.ForceMeshUpdate();
		if(currCount < minCards)
		{
			Debug.Log(currCount);
			for(int i = 0; i < currCount.ToString().Length; ++i)
			{
				int meshIndex = _statsText.textInfo.characterInfo[i].materialReferenceIndex;
				int vertexIndex = _statsText.textInfo.characterInfo[i].vertexIndex;
				Color32[] vertexColors = _statsText.textInfo.meshInfo[meshIndex].colors32;

				for(int j = 0; j < 4; ++j)
				{
					vertexColors[vertexIndex + j] = Color.red;
				}
				_statsText.UpdateVertexData(TMP_VertexDataUpdateFlags.All);
			}
		}
		_statsText.UpdateVertexData(TMP_VertexDataUpdateFlags.All);
	}
}
