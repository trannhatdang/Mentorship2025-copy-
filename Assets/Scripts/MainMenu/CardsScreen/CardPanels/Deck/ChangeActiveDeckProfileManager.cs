using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ChangeActiveDeckProfileManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] DeckProfilesSO _deckProfilesSO;
    [SerializeField] GameObject _deckProfilesPrefab;
    private List<DeckProfiles> _deckProfiles = new List<DeckProfiles>();
    private int _currMax;

	void Start()
	{
		for(int i = 0; i < 9; ++i)
		{
			_deckProfiles.Add(Instantiate(_deckProfilesPrefab, transform).GetComponentInChildren<DeckProfiles>());
			_deckProfiles[i].Init(this, i, i == _deckProfilesSO.PlayerCurrentDeck);
		}
	}

	public void ChangeDeck(int id)
	{
		_deckProfilesSO.ChangeDeck(id);
	}
}
