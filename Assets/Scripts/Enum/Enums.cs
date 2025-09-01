using UnityEngine;

public enum SpecialEffectType
{
    None,
    Stun,
    EmotionExchange,
    EnemyBackToNeutral,
    BounceBackDmg,
    RevertPlayerHPAndEmotion,
    EmotionLock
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