using UnityEngine;
using TMPro;
using UnityEngine.EventSystems;
public class CharPanelUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Emotion Event")]
    // Ref in EmotionHandler.
    [SerializeField] protected EmotionStateEventChannelSO emotionStateEventChannelSO;

    [Header("Emotion Text")]
    [SerializeField] protected TextMeshProUGUI emotionText;

    [Header("Emotion Effect")]
    [SerializeField] protected GameObject joyEffect;
    [SerializeField] protected GameObject angerEffect;
    [SerializeField] protected GameObject sorrowEffect;
    [SerializeField] protected GameObject fearEffect;

    [Header("UI Events")]
    // Ref in EmotionHandler.
    public BoolEventChannelSO onHoverAvtPanelEventSO;

    protected virtual void OnEnable()
    {
        emotionStateEventChannelSO.EventChannel += DisplayEmotion;
    }
    protected virtual void OnDisable()
    {
        emotionStateEventChannelSO.EventChannel -= DisplayEmotion;
    }
    private void Start() {
        DisplayEmotionUIEffect(EmotionState.Neutral);
    }
    protected virtual void DisplayEmotion(EmotionState emotionState)
    {
        if (emotionText != null)
        {
            emotionText.text = emotionState.ToString();
        }

        DisplayEmotionUIEffect(emotionState);
    }

    protected virtual void DisplayEmotionUIEffect(EmotionState emotionState)
    {
        switch (emotionState)
        {
            case EmotionState.Joy:
                joyEffect.SetActive(true);
                angerEffect.SetActive(false);
                sorrowEffect.SetActive(false);
                fearEffect.SetActive(false);
                break;
            case EmotionState.Anger:
                joyEffect.SetActive(false);
                angerEffect.SetActive(true);
                sorrowEffect.SetActive(false);
                fearEffect.SetActive(false);
                break;
            case EmotionState.Sorrow:
                joyEffect.SetActive(false);
                angerEffect.SetActive(false);
                sorrowEffect.SetActive(true);
                fearEffect.SetActive(false);
                break;
            case EmotionState.Fear:
                joyEffect.SetActive(false);
                angerEffect.SetActive(false);
                sorrowEffect.SetActive(false);
                fearEffect.SetActive(true);
                break;
            case EmotionState.Euphoria: // Treated as Joy
                joyEffect.SetActive(true);
                angerEffect.SetActive(false);
                sorrowEffect.SetActive(false);
                fearEffect.SetActive(false);
                break;
            case EmotionState.Despair: // Treated as Sorrow
                joyEffect.SetActive(false);
                angerEffect.SetActive(false);
                sorrowEffect.SetActive(true);
                fearEffect.SetActive(false);
                break;
            case EmotionState.Rage: // Treated as Anger
                joyEffect.SetActive(false);
                angerEffect.SetActive(true);
                sorrowEffect.SetActive(false);
                fearEffect.SetActive(false);
                break;
            case EmotionState.Paranoia: // Treated as Fear
                joyEffect.SetActive(false);
                angerEffect.SetActive(false);
                sorrowEffect.SetActive(false);
                fearEffect.SetActive(true);
                break;
            default:// Neutral
                joyEffect.SetActive(false);
                angerEffect.SetActive(false);
                sorrowEffect.SetActive(false);
                fearEffect.SetActive(false);
                break;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        onHoverAvtPanelEventSO.RaiseEvent(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        onHoverAvtPanelEventSO.RaiseEvent(false);
    }
}
