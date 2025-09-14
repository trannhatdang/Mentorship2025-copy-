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
    public const string AngerInfoText = "";
    public const string RageInfoText = "";
    public const string JoyInfoText = "";
    public const string EUphoriaInfoText = "";
    public const string FearInfoText = "";
    public const string ParanoiaInfoText = "";
    public const string SorrowInfoText = "";
    public const string DespairInfoText = "";

}
