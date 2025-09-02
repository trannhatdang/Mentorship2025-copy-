using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
public class CardContainerTutorial : CardContainer
{
    [Header("User Card Management")]
    [SerializeField] private List<GameObject> _cardParents = new List<GameObject>();
    void Start()
    {
        _userCards = GetComponentsInChildren<CardBase>(true).ToList();

        foreach (var card in _userCards)
        {
            _cardParents.Add(card.gameObject.transform.parent.gameObject);
        }

    }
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

    public override void DrawCard()
    {
        if (_currentActiveCards.Count >= _maxActiveCards) return;

        
    }
}
