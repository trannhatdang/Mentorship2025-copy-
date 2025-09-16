using UnityEngine;

// A list of current special effects that can be applied to characters
public enum SpecialEffectType
{
    None,
    Stun, // Stun, character cannot do anything, and lose their turn
    EmotionExchange, // Swap player's and enemy's current emotion
    EnemyBackToNeutral, // Enemy back to neutral emotion
    BounceBackDmg, // Reflect damage back to attacker
    LoopBounceBackDmgWithHeal, // Reflect damage back to attacker and heal self
    RevertPlayerHPAndEmotion, // Revert player HP and emotion to the start of the turn
    EmotionLock, // Lock current emotion, cannot be changed (Currently implementing in EmotionLock class)
    ReduceHP, // Reduce HP by a certain amount
    HealFromAttack, // Heal by a certain amount when attacking
    RetriveDiscardedCard, // Retrive a random card from discard pile to hand
    ReshuffleAllCards, // Reshuffle all cards in hand
    DisArm // Cannot use attack cards
}

public enum BoostType
{
    Flat,
    Percentage
}

public enum PlayerDataLog
{
    HealthLastRound,
    DamageTakenLastRound,
}

public enum EnemyDataLog
{
    HealthLastRound,
    DamageDealtLastRound
}