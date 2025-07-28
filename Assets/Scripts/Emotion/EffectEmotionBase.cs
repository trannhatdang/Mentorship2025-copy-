using UnityEngine;

public class EffectEmotionBase : EmotionBase
{
    [SerializeField] protected EmotionState opposedEmotion;
    public EmotionState GetOpposedEmotion()
    {
        return opposedEmotion;
    }
    public void SetOpposedEmotion(EmotionState emotion)
    {
        opposedEmotion = emotion;
    }
    
}
