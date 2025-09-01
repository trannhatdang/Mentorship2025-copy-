using System;
using UnityEngine;

public enum EmotionState
{
    Neutral,
    Joy,
    Sorrow,
    Anger,
    Fear,
    None
}
public static class EmotionManager
{
    // Get hit has a chance to turn into Anger.
    private static float AngerHitPercent = 15f;

    // HP below 30% has a chance to turn into Fear.
    private static float SorrowLowHPThreshold = 30f;
    private static float SorrowLowHPPercent = 25f;

    // Dodge success has a chance to turn into Joy.
    private static float JoyDodgePercent = 10f;

    // Facing with Anger foe has a chance to turn into Fear.
    private static float FearFacedAngerPercent = 10f;

    public static bool Disabled = true; //disable feature
    public static bool EnableDodge = false;

    public static bool OnHitEvent(EmotionHandler emotionHandler)
    {
	if(Disabled)
	{
		return false;
	}

        if (Utils.GetPercent(AngerHitPercent))
        {
            emotionHandler.ChangeEmotion(EmotionState.Anger);
            return true;
        }
        return false;
    }

    public static bool OnDodgeEvent(EmotionHandler emotionHandler)
    {
	if(Disabled && !EnableDodge)
	{
		return false;
	}
        if (Utils.GetPercent(JoyDodgePercent) || EnableDodge)
        {
            emotionHandler.ChangeEmotion(EmotionState.Joy);
            return true;
        }
        return false;
    }

    public static bool OnLowHPEvent(EmotionHandler emotionHandler, float currentHP, float maxHP)
    {
	if(Disabled)
	{
		return false;
	}

        if (currentHP / maxHP < SorrowLowHPThreshold / 100f && Utils.GetPercent(SorrowLowHPPercent))
        {
            emotionHandler.ChangeEmotion(EmotionState.Sorrow);
            return true;
        }
        return false;
    }

    public static bool OnFaceAngerEvent(EmotionHandler player, EmotionHandler enemy)
    {
	if(Disabled)
	{
		return false;
	}

        if (enemy.currentEmotion.GetCurrentEmotion() == EmotionState.Anger
            && Utils.GetPercent(FearFacedAngerPercent))
        {
            player.ChangeEmotion(EmotionState.Fear);
            return true;
        }
        return false;
    }
}
