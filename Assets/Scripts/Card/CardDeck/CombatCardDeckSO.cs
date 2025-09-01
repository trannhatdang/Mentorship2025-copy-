using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CombatCardDeckSO", menuName = "Card/CombatCardDeckSO")]
public class CombatCardDeckSO : ScriptableObject
{
    [SerializeField] private List<CardBase> _combatCards;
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
}