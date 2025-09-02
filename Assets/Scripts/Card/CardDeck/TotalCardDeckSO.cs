using System.Collections.Generic;
using UnityEngine;

// This contains all cards in the game, including non-combat cards.
[CreateAssetMenu(fileName = "TotalCardDeckSO", menuName = "Card/TotalCardDeckSO")]
public class TotalCardDeckSO : ScriptableObject
{
    [SerializeField] private List<CardBase> _totalCards;
    public List<CardBase> GetCombatCards()
    {
        return _totalCards;
    }
    public void AddCard(CardBase card)
    {
        _totalCards.Add(card);
    }
}
