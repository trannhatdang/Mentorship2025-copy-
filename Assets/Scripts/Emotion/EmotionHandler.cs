using UnityEngine;

public class EmotionHandler : MonoBehaviour
{
    [Header("Character")]
    [SerializeField] private CharacterBase _character;

    [Header("Emotions")]
    [SerializeField] private JoyEmotion _joyEmotion;
    [SerializeField] private SorrowEmotion _sorrowEmotion;
    [SerializeField] private AngerEmotion _angerEmotion;
    [SerializeField] private FearEmotion _fearEmotion;
    [SerializeField] private NeutralEmotion _neutralEmotion;
    public EmotionBase currentEmotion{ get; private set; }
    private void Awake()
    {
        SetDefaultEmotion();
    }
    private void SetDefaultEmotion()
    {
        currentEmotion = _neutralEmotion;
        currentEmotion.RegisterEffect();
    }
    public void ChangeEmotion(EmotionState emotion, bool useEffect = false)
    {
        if (currentEmotion == null)
        {
            SetDefaultEmotion();
        }

        currentEmotion.UnregisterEffect();

        switch (emotion)
        {
            case EmotionState.Joy:
                currentEmotion = _joyEmotion;
                break;
            case EmotionState.Sorrow:
                currentEmotion = _sorrowEmotion;
                break;
            case EmotionState.Anger:
                currentEmotion = _angerEmotion;
                break;
            case EmotionState.Fear:
                currentEmotion = _fearEmotion;
                break;
            default:
                Debug.LogWarning("Unknown emotion state.");
                return;
        }

        currentEmotion.RegisterEffect();
        if (useEffect)
        {
            currentEmotion.GetEffect();
        }
    }

    public void Change2JoyEmotion()
    {
        ChangeEmotion(EmotionState.Joy);
    }
    public void Change2SorrowEmotion()
    {
        ChangeEmotion(EmotionState.Sorrow, true);
    }
    public void Change2AngerEmotion()
    {
        ChangeEmotion(EmotionState.Anger, true);
    }
    public void Change2FearEmotion()
    {
        ChangeEmotion(EmotionState.Fear, true);
    }
    public void Change2NeutralEmotion()
    {
        ChangeEmotion(EmotionState.Neutral, true);
    }
}
