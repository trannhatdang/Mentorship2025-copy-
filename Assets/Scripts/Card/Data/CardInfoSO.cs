/*
CREATED BY: Son
DATE: 2025-07-28
LAST MODIFIED: 2025-08-02 - Only one variable for emotion change, removed emotion probabilities. 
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
    public string shortDescription; // The short description to write on the card
    public int fpCost; // The FP cost of the card
    public Sprite cardIcon; // The icon of the card

    [Header("Emotion Change")]
    public EmotionState emotionChange; // The emotion that this card will change the player's emotion to

    [Header("Player Stats Effects")]
    public StatsModifier hpHeal; // Flat amount or percentage of HP to heal or reduce
    public StatsModifier atkBoost; // Flat amount or percentage of ATK to boost or reduce
    public StatsModifier defBoost; // Flat amount or percentage of DEF to boost or reduce
    public StatsModifier dodgeBoost; // Flat amount or percentage of Dodge to boost or reduce
    public StatsModifier critBoost; // Flat amount or percentage of Crit to boost or reduce

    [Header("Enemy Effects")]
    public EmotionState eEmotionChange; // The emotion that this card will change the enemy's emotion to
    public StatsModifier eHpHeal; // Flat amount or percentage of HP to heal or reduce
    public StatsModifier eAtkBoost; // Flat amount or percentage of ATK to boost or reduce
    public StatsModifier eDefBoost; // Flat amount or percentage of DEF to boost or reduce
    public StatsModifier eDodgeBoost; // Flat amount or percentage of Dodge to boost or reduce
    public StatsModifier eCritBoost; // Flat amount or percentage of Crit to boost or reduce

    [Header("Special Effect")]
    public SpecialEffectType specialEffectType; // The type of special effect 

    public uint specialEffectRounds; // The number of rounds the special effect lasts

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
    public StatsModifier(float percentAmount = 0, int flatAmount = 0, uint numberOfRounds = 0)
    {
        if(percentAmount < -100 || percentAmount > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(percentAmount), "Percent amount must be between -100 and 100.");
        }
        this.percentAmount = percentAmount;
        this.flatAmount = flatAmount;
        this.numberOfRounds = numberOfRounds;
    }
    [Range(-100, 100)]
    public float percentAmount; // Percentage amount to modify the stat
    public int flatAmount; // Flat amount to modify the stat
    public uint numberOfRounds; // Number of rounds the effect lasts
}