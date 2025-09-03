using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CombatCardDeckSO", menuName = "Card/CombatCardDeckSO")]
public class CombatCardDeckSO : ScriptableObject
{
    [SerializeField] private List<CardBase> _combatCards;
    [SerializeField] private TotalCardDeckSO _totalCardDeckSO;
    public int maxCardsBeforeCombat = 8;
    public List<CardBase> GetCombatCards()
    {
        return _combatCards;
    }
    public bool AddCard(CardBase card)
    {
        if (_combatCards.Count >= maxCardsBeforeCombat) return false;

        _combatCards.Add(card);
        return true;
    }
    
    // This function is called to choose 8 cards from total card deck before getting combat.
    public void Init() { }
}