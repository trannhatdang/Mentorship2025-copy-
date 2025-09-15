/*
Euphoria Emotion Class
Inherits from JoyEmotion. This is a special state of Joy.
*/
using Cysharp.Threading.Tasks;
using UnityEngine;

public class EuphoriaEmotion : JoyEmotion
{
    [SerializeField] private EmotionStateEventChannelSO _onSpecialEmotionEndEventSO;
    // ------------ properties ------------
    private float _healAmountUpgrade = 40f; // Euphoria heals double the amount of Joy
    private bool _isUnregistering = false;
    protected override void Awake()
    {
        emotionHandler = transform.parent.parent.GetComponent<EmotionHandler>();
        if (emotionHandler == null)
        {
            Debug.LogWarning("EmotionHandler not found in parent.");
        }
    }
    public async override UniTask RegisterEffect()
    {
        if (emotionHandler.GetCharacter() is Player)
        {
            Debug.LogError("Euphoria registered, heal amount doubled from " + _healAmount + " to " + _healAmountUpgrade);
        }
        else
        {
            Debug.LogWarning("EuphoriaEmotion is not applied to Player.");
        }
        await base.RegisterEffect();
    }
    public async override UniTask UnregisterEffect()
    {
        if (_isUnregistering) return;
        _isUnregistering = true;
        await base.UnregisterEffect();
        // _onSpecialEmotionEndEventSO?.RaiseEvent(this.currentEmotion);
        _isUnregistering = false;
    }
}
