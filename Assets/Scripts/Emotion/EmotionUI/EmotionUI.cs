using TMPro;
using UnityEngine;

public class EmotionUI : MonoBehaviour
{
    // Ref in EmotionHandler.
    [SerializeField] private EmotionStateEventChannelSO _emotionStateEventChannelSO;
    private TextMeshProUGUI _emotionText;
    private void Awake()
    {
        _emotionText = GetComponent<TextMeshProUGUI>();

    }
    private void OnEnable() {
        _emotionStateEventChannelSO.EventChannel += DisplayEmotion;
    }
    private void OnDisable() {
        _emotionStateEventChannelSO.EventChannel -= DisplayEmotion;
    }
    private void DisplayEmotion(EmotionState emotionState)
    {
        Debug.Log($"EmotionUI: Displaying emotion state: {emotionState}");  
        if (_emotionText != null)
        {
            _emotionText.text = emotionState.ToString();
        }
    }
}
