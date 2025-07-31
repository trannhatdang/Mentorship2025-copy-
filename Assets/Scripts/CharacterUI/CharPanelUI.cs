using UnityEngine;
using TMPro;
public class CharPanelUI : MonoBehaviour
{
    [Header("Emotion Event")]
    // Ref in EmotionHandler.
    [SerializeField] protected EmotionStateEventChannelSO emotionStateEventChannelSO;

    [Header("Emotion Text")]
    [SerializeField] protected TextMeshProUGUI emotionText;

    protected virtual void OnEnable() {
        emotionStateEventChannelSO.EventChannel += DisplayEmotion;
    }
    protected virtual void OnDisable() {
        emotionStateEventChannelSO.EventChannel -= DisplayEmotion;
    }
    protected virtual void DisplayEmotion(EmotionState emotionState)
    {
        Debug.Log($"EmotionUI: Displaying emotion state: {emotionState}");  
        if (emotionText != null)
        {
            emotionText.text = emotionState.ToString();
        }
    }
}
