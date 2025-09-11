/*
Euphoria Emotion Class
Inherits from JoyEmotion. This is a special state of Joy.
*/
using Cysharp.Threading.Tasks;
using UnityEngine;

public class EuphoriaEmotion : JoyEmotion
{
    // ------------ properties ------------
    private float _healMultiplier = 2f; // Euphoria heals double the amount of Joy 

    public async override UniTask RegisterEffect()
    {
        if (emotionHandler.GetCharacter() is Player)
        {
            _healAmount *= _healMultiplier; // Double the heal amount
        }
        else
        {
            Debug.LogWarning("EuphoriaEmotion is not applied to Player.");
        }
        await base.RegisterEffect();
    }
    public async override UniTask UnregisterEffect()
    {
        Player currentPlayer = emotionHandler.GetCharacter() as Player;
        currentPlayer.cardEffectController.AddEffect(new StatBoost(CharStat.DEF, -50, BoostType.Percentage, 2, true, true));
        currentPlayer.cardEffectController.AddEffect(new EmotionLock(EmotionState.Neutral, 1));
        await base.UnregisterEffect();
    }
}
