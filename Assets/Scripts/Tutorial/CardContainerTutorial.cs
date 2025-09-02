using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
public class CardContainerTutorial : MonoBehaviour
{
    [Header("User Card Management")]
    [SerializeField] protected VoidEventChannelSO _onPlayerBeginTurn;
    [SerializeField] private List<GameObject> _cardParents = new List<GameObject>();
    private List<CardBase> _userCards = new List<CardBase>();
    void Awake()
    {
        _userCards = GetComponentsInChildren<CardBase>(true).ToList();

        foreach (var card in _userCards)
        {
            _cardParents.Add(card.gameObject.transform.parent.gameObject);
        }
        DeactivateAllCards();
        _onPlayerBeginTurn.EventChannel += OnPlayerBeginTurn;

    }
    private void OnDisable()
    {
        _onPlayerBeginTurn.EventChannel -= OnPlayerBeginTurn;
    }

    private void OnPlayerBeginTurn()
    {
        DeactivateAllCards();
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

    public void ActivateSpecificCard(int idx)
    {
        _cardParents[idx].SetActive(true);
        if (_cardParents[idx].transform.GetChild(0).gameObject.activeSelf == false)
        {
            _cardParents[idx].transform.GetChild(0).gameObject.SetActive(true); // Ensure the first child (the card) is active
        }
    }

    public void SetCardUninteractable(int idx)
    {
        _cardParents[idx].transform.GetChild(0).gameObject.GetComponent<TutorialCard>()._isExecutable = false;
    }
}
