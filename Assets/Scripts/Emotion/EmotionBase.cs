using UnityEngine;

public class EmotionBase : MonoBehaviour
{
    [SerializeField] protected EmotionState currentEmotion;
    public virtual void RegisterEffect(){}
    public virtual void UnregisterEffect(){}

    public EmotionState GetCurrentEmotion()
    {
        return currentEmotion;
    }
    
    public void SetCurrentEmotion(EmotionState emotion)
    {
        currentEmotion = emotion;
    }
    
}
