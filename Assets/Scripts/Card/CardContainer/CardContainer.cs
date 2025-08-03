using System.Collections.Generic;
using UnityEngine;
public class CardContainer : MonoBehaviour
{
    [Header("User Card Management")]
    [SerializeField] private VoidEventChannelSO _onPlayerBeginTurn;
    [SerializeField] private List<CardBase> _userCards = new List<CardBase>();
    [SerializeField] private List<GameObject> _cardParents = new List<GameObject>();
    private int maxActiveCards = 4; // Maximum number of cards that can be active at once
    private void OnEnable()
    {
        _onPlayerBeginTurn.EventChannel += OnPlayerBeginTurn;
    }
    private void OnDisable()
    {
        _onPlayerBeginTurn.EventChannel -= OnPlayerBeginTurn;
    }

    private void OnPlayerBeginTurn()
    {
        // Handle the event when the player's turn begins
        // You can implement your logic here
        ActivateRandomCards(); // Activate random cards at the start of the player's turn
    }

    private void ActivateRandomCards()
    {
        DeactivateAllCards(); // Deactivate all cards before activating new ones
        HashSet<int> selectedIndices = new HashSet<int>();
        while(selectedIndices.Count < maxActiveCards && selectedIndices.Count < _userCards.Count)
        {
            int randomIndex = Random.Range(0, _userCards.Count);
            selectedIndices.Add(randomIndex);
        }
        foreach (var idx in selectedIndices)
        {
            _cardParents[idx].SetActive(true); // Activate the selected card parents
        }
    }

    private void DeactivateAllCards()
    {
        foreach (var parent in _cardParents)
        {
            parent.SetActive(false);
        }
    }
}
