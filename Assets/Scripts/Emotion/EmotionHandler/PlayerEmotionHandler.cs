using UnityEngine;

public class PlayerEmotionHandler : EmotionHandler
{
    [Header("Events")]
    [SerializeField] private EmotionStateEventChannelSO _specialEmotionEndEventSO;
    [SerializeField] protected EuphoriaEmotion euphoriaEmotion;
    [SerializeField] protected DespairEmotion despairEmotion;
    [SerializeField] protected RageEmotion rageEmotion;
    [SerializeField] protected ParanoiaEmotion paranoiaEmotion;

    protected override void OnEnable()
    {
        base.OnEnable();
        _specialEmotionEndEventSO.EventChannel += OnSpecialEmotionEnd;
    }
    protected override void OnDisable()
    {
        base.OnDisable();
        _specialEmotionEndEventSO.EventChannel -= OnSpecialEmotionEnd;

    }

    private void OnSpecialEmotionEnd(EmotionState emotionState)
    {
        Debug.Log("<EmotionHandler.cs>: Special emotion " + emotionState + " ended for " + character.name);
        // switch (emotionState)
        // {
        //     case EmotionState.Euphoria:
        //         await euphoriaEmotion.UnregisterEffect();
        //         break;
        //     case EmotionState.Despair:
        //         await despairEmotion.UnregisterEffect();
        //         break;
        //     case EmotionState.Rage:
        //         await rageEmotion.UnregisterEffect();
        //         break;
        //     case EmotionState.Paranoia:
        //         await paranoiaEmotion.UnregisterEffect();
        //         break;
        //     default:
        //         Debug.LogWarning("<EmotionHandler.cs>: Received OnSpecialEmotionEnd for non-special emotion " + emotionState);
        //         break;
        // }        
        // currentEmotion = neutralEmotion;
        // emotionStateEventChannelSO.RaiseEvent(currentEmotion.GetCurrentEmotion());
        // ChangeEmotion(EmotionState.Neutral);
        Debug.Log("<EmotionHandler.cs>: Changed to Neutral emotion for " + currentEmotion);
    }
    protected override void SwitchEmotion(EmotionState emotion)
    {
        base.SwitchEmotion(emotion);
        switch (emotion)
        {
            case EmotionState.Euphoria:
                currentEmotion = euphoriaEmotion;
                break;
            case EmotionState.Despair:
                currentEmotion = despairEmotion;
                break;
            case EmotionState.Rage:
                currentEmotion = rageEmotion;
                break;
            case EmotionState.Paranoia:
                currentEmotion = paranoiaEmotion;
                break;
            default:
                return;
        }
    }
}
