using UnityEngine;

public enum SpecialEffectType
{
    None,
    Stun,
    EmotionExchange,
    EnemyBackToNeutral,
    BounceBackDmg,
    LoopBounceBackDmgWithHeal,
    RevertPlayerHPAndEmotion,
    EmotionLock,
    ReduceHP,
    HealFromAttack,
    RetriveDiscardedCard,
    ReshuffleAllCards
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