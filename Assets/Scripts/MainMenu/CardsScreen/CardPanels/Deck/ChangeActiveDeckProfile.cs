using UnityEngine;
using UnityEngine.EventSystems;

public class ChangeActiveDeckProfile : MonoBehaviour, IPointerClickHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] int _profileID;
    void Start()
    {
    }
    public void OnPointerClick(PointerEventData eventData)
    {
	DeckManager.Instance.ChangeDeck(_profileID);
    }
}
