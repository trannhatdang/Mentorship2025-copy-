using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
public class CardContainer : MonoBehaviour
{
    [Header("User Card Management")]
    [SerializeField] private VoidEventChannelSO _onPlayerBeginTurn;
    [SerializeField] private List<CardBase> _userCards = new List<CardBase>();
    [SerializeField] private List<GameObject> _cardParents = new List<GameObject>();
    private int maxActiveCards = 4; // Maximum number of cards that can be active at once
    private void Awake()
    {
        _onPlayerBeginTurn.EventChannel += OnPlayerBeginTurn;
    }
    private void OnDestroy()
    {
        _onPlayerBeginTurn.EventChannel -= OnPlayerBeginTurn;
    }

    private void OnPlayerBeginTurn()
    {
        DeactivateAllCards();
        
        ActivateRandomCards();
    }
    private void DeactivateAllCards()
    {
        foreach (var card in _userCards)
        {
            card.gameObject.SetActive(false); // Deactivate each card
        }
        foreach (var parent in _cardParents)
        {
            parent.SetActive(false);
        }
    }
    private void ActivateRandomCards()
    {
        HashSet<int> selectedIndices = new HashSet<int>();
        while (selectedIndices.Count < maxActiveCards && selectedIndices.Count < _cardParents.Count)
        {
            int randomIndex = Random.Range(0, _cardParents.Count);
            selectedIndices.Add(randomIndex);
        }
        foreach (var idx in selectedIndices)
        {
            _cardParents[idx].SetActive(true); // Activate the selected card parents
            if(_cardParents[idx].transform.GetChild(0).gameObject.activeSelf == false)
            {
                _cardParents[idx].transform.GetChild(0).gameObject.SetActive(true); // Ensure the first child (the card) is active
            }
        }
    }
    // private async void OnPlayerBeginTurn()
    // {
    //     await DeactivateAllCards(); // Deactivate all cards before activating new ones
    //     UniTask.Delay(500).Forget(); // Optional delay to simulate some processing time
    //     // Handle the event when the player's turn begins
    //     // You can implement your logic here
    //     await ActivateRandomCards(); // Activate random cards at the start of the player's turn
    // }

    // private async UniTask ActivateRandomCards()
    // {
    //     await UniTask.Yield();
    //     HashSet<int> selectedIndices = new HashSet<int>();
    //     while(selectedIndices.Count < maxActiveCards && selectedIndices.Count < _cardParents.Count)
    //     {
    //         int randomIndex = Random.Range(0, _cardParents.Count);
    //         selectedIndices.Add(randomIndex);
    //     }
    //     foreach (var idx in selectedIndices)
    //     {
    //         // Debug.Log($"Activating card at index: {idx}");
    //         _cardParents[idx].SetActive(true); // Activate the selected card parents
    //     }
    //     await UniTask.Yield();
    // }

    // private async UniTask DeactivateAllCards()
    // {
    //     foreach (var parent in _cardParents)
    //     {
    //         parent.SetActive(false);
    //     }
    //     await UniTask.Yield();
    // }
}
