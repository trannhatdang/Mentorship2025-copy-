using System;
using UnityEngine;

public enum EmotionState
{
    Neutral,
    Joy,
    Sorrow,
    Anger,
    Fear,
    Euphoria, // Special state of Joy, not used in current implementation
    Despair,   // Special state of Sorrow, not used in current implementation
    Rage,     // Special state of Anger, not used in current implementation
    Paranoia, // Special state of Fear, not used in current implementation
    None
}
public static class EmotionManager
{
    public const string NeutralInfoText = "Neutral: does nothing.";
    public const string AngerInfoText = "Anger: attacks opponent.";
    public const string RageInfoText = "Rage: Deals massive damage.\nTrade-off: 30% hitting yourself.";
    public const string JoyInfoText = "Joy: heals HP.";
    public const string EuphoriaInfoText = "Euphoria: Drain an amount of the opponent's HP.\nTrade-off: -50% DEF in 2 rounds.";
    public const string FearInfoText = "Fear: + Dodge rate.";
    public const string ParanoiaInfoText = "Paranoia: 100% Dodge.\nTrade-off: can not attack in 2 rounds.";
    public const string SorrowInfoText = "Sorrow: shares 30% of in-damage with opponent when getting hit.";
    public const string DespairInfoText = "Despair: shares 50% of in-damage, cause blood loss effect when hit.\nTrade-off: -50% ATK in 3 rounds.";

    // The percent that when character faces anger opponent.
    public const float FearFaceAngerRatio = 20;
    public static bool OnFaceAnger()
    {
        if (UnityEngine.Random.Range(0, 100) < FearFaceAngerRatio) return true;
        return false;
    }

}
