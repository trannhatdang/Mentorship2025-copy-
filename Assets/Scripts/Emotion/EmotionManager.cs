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
    // // Get hit has a chance to turn into Anger.
    // public static float AngerHitPercent = 15f;

    // // HP below 30% has a chance to turn into Fear.
    // public static float SorrowLowHPThreshold = 30f;
    // public static float SorrowLowHPPercent = 25f;

    // // Dodge success has a chance to turn into Joy.
    // public static float JoyDodgePercent = 10f;

    // // Facing with Anger foe has a chance to turn into Fear.
    // public static float FearFacedAngerPercent = 10f;

    // public static bool OnHitEvent(EmotionHandler emotionHandler)
    // {
    //     if (Utils.GetPercent(AngerHitPercent))
    //     {
    //         emotionHandler.ChangeEmotion(EmotionState.Anger);
    //         return true;
    //     }
    //     return false;
    // }

    // public static bool OnDodgeEvent(EmotionHandler emotionHandler)
    // {
    //     if (Utils.GetPercent(JoyDodgePercent))
    //     {
    //         emotionHandler.ChangeEmotion(EmotionState.Joy);
    //         return true;
    //     }
    //     return false;
    // }

    // public static bool OnLowHPEvent(EmotionHandler emotionHandler, float currentHP, float maxHP)
    // {
    //     if (currentHP / maxHP < SorrowLowHPThreshold / 100f && Utils.GetPercent(SorrowLowHPPercent))
    //     {
    //         emotionHandler.ChangeEmotion(EmotionState.Sorrow);
    //         return true;
    //     }
    //     return false;
    // }

    // public static bool OnFaceAngerEvent(EmotionHandler player, EmotionHandler enemy)
    // {
    //     if (enemy.currentEmotion.GetCurrentEmotion() == EmotionState.Anger
    //         && Utils.GetPercent(FearFacedAngerPercent))
    //     {
    //         player.ChangeEmotion(EmotionState.Fear);
    //         return true;
    //     }
    //     return false;
    // }
}
