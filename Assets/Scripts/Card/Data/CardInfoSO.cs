/*
CREATED BY: Son
DATE: 2025-07-28
DESCRIPTION: CardInfoSO class that holds all the information for a card.
This is a ScriptableObject that contains properties such as card name, description, effect description, FP cost, icon, emotion probabilities, character stats effects, and card levelling information.
*/
using System;
using UnityEngine;

[CreateAssetMenu(fileName = "CardInfoSO")]
public class CardInfoSO : ScriptableObject
{
    [Header("Basic Info")]
    public string cardName; // The name of the card
    public string cardDescription; // The description of the card
    public string cardEffectDescription; // The description of the card's effect
    public int fpCost; // The FP cost of the card
    public Sprite cardIcon; // The icon of the card

    [Header("Emotion Probabilities")]
    [Range(0, 100)]
    public float chanceToJoy; // Probability to change into Joy
    [Range(0, 100)]
    public float chanceToSorrow; // Probability to change into Sorrow
    [Range(0, 100)]
    public float chanceToAnger; // Probability to change into Anger
    [Range(0, 100)]
    public float chanceToFear; // Probability to change into Fear

    [Header("Character Stats Effects")]
    public StatsModifier hpHeal; // Flat amount or percentage of HP to heal or reduce
    public StatsModifier atkBoost; // Flat amount or percentage of ATK to boost or reduce
    public StatsModifier defBoost; // Flat amount or percentage of DEF to boost or reduce
    public StatsModifier dodgeBoost; // Flat amount or percentage of Dodge to boost or reduce

    [Header("Card Levelling")]
    public int level; // The current level of the card
    public CardInfoSO upgradedCard; // The card that this card can be upgraded to
};

/*
CREATED BY: Son
DATE: 2025-07-28
DESCRIPTION: StatsModifier struct that holds the modification values for character stats.
*/
[System.Serializable]
public struct StatsModifier {
    public StatsModifier(float percentAmount = 0, int flatAmount = 0)
    {
        if(percentAmount < -100 || percentAmount > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(percentAmount), "Percent amount must be between -100 and 100.");
        }
        this.percentAmount = percentAmount;
        this.flatAmount = flatAmount;
    }
    [Range(-100, 100)]
    public float percentAmount; // Percentage amount to modify the stat
    public int flatAmount; // Flat amount to modify the stat
}