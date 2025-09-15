/*
Lock the emotion of the target emotion effect controller's character
*/
using UnityEngine;

public class EmotionLock : ICardEffect
{
    public EmotionState lockedEmotion { get; private set; }
    public int remainingRounds { get; set; }
    public bool isExpired { get; private set; }

    public EmotionLock(EmotionState emotion, int rounds)
    {
        lockedEmotion = emotion;
        remainingRounds = rounds; // Always add 1 to account for the current round
    }

    public void OnTurnStart(CardEffectController controller)
    {
        remainingRounds--;
        ApplyEffect(controller);
        if (remainingRounds < 0)
        {
            OnExpire(controller);
        }
    }

    public void ApplyEffect(CardEffectController controller)
    {
        if(!SynergyManager.Instance.isSpecialEmotion) controller.characterEmotionHandler.ChangeEmotion(lockedEmotion);
    }

    public void OnExpire(CardEffectController controller)
    {
        Debug.Log("Emotion lock on " + lockedEmotion + " has expired.");
        isExpired = true;
    }
    
    public string ToStringEffect()
    {
        return "Emotion Lock: " + lockedEmotion.ToString() + ", Remaining Rounds: " + remainingRounds;
    }
}
