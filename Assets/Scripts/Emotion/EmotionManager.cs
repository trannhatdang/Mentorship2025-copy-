using System;
using UnityEngine;

public enum EmotionState
{
    Neutral,
    Joy,
    Sorrow,
    Anger,
    Fear,
}
public static class EmotionManager
{
    // Get hit has a chance to turn into Anger.
    public static float AngerHitPercent = 15f;

    // HP below 30% has a chance to turn into Fear.
    public static float SorrowLowHPThreshold = 30f;
    public static float SorrowLowHPPercent = 25f;

    // Dodge success has a chance to turn into Joy.
    public static float JoyDodgePercent = 10f;

    // Facing with Anger foe has a chance to turn into Fear.
    public static float FearFacedAngerPercent = 15f;

    public static void OnHitEvent(EmotionHandler emotionHandler)
    {
        if (Utils.GetPercent(AngerHitPercent))
        {
            emotionHandler.ChangeEmotion(EmotionState.Anger);
        }
    }

    public static void OnDodgeEvent(EmotionHandler emotionHandler)
    {
        if (Utils.GetPercent(JoyDodgePercent))
        {
            emotionHandler.ChangeEmotion(EmotionState.Joy);
        }
    }

    public static void OnLowHPEvent(EmotionHandler emotionHandler, float currentHP, float maxHP)
    {
        if (currentHP / maxHP < SorrowLowHPThreshold / 100f && Utils.GetPercent(SorrowLowHPPercent))
        {
            emotionHandler.ChangeEmotion(EmotionState.Sorrow);
        }
    }
}
