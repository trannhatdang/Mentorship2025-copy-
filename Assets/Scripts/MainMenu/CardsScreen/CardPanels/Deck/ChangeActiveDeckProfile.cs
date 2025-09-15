using UnityEngine;
using UnityEngine.EventSystems;

public class ChangeActiveDeckProfile : MonoBehaviour, IPointerClickHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] int _profileID;
    [SerializeField] DeckProfilesSO _deckProfiles;
    public void OnPointerClick(PointerEventData eventData)
    {
	    _deckProfiles.ChangeDeck(_profileID);
    }
}
