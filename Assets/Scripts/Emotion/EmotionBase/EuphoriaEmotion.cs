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
}
