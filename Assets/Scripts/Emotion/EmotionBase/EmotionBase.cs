using Cysharp.Threading.Tasks;
using UnityEngine;

public class EmotionBase : MonoBehaviour
{
    [SerializeField] protected EmotionState currentEmotion;
    protected EmotionHandler emotionHandler;
    public async virtual UniTask RegisterEffect()
    {
        await UniTask.CompletedTask;
    }
    public async virtual UniTask UnregisterEffect()
    {
        await UniTask.CompletedTask;
    }
    protected virtual void Awake()
    {
        emotionHandler = transform.parent.GetComponent<EmotionHandler>();
        if (emotionHandler == null)
        {
            Debug.LogError("EmotionHandler not found in parent.");
        }
    }
    public EmotionState GetCurrentEmotion()
    {
        return currentEmotion;
    }

    public void SetCurrentEmotion(EmotionState emotion)
    {
        currentEmotion = emotion;
    }

}
