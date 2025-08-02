using System;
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

    // Ref in EmotionUI.
    [SerializeField] public EmotionStateEventChannelSO _emotionStateEventChannelSO;
    public EmotionBase currentEmotion { get; private set; }
    private void Start()
    {
        SetDefaultEmotion();
    }
    private void OnEnable()
    {
        _character.OnHitEvent += GetHit;
    }
    private void OnDisable()
    {
        _character.OnHitEvent -= GetHit;
    }

    // If currentEmotion is null, set it to default NeutralEmotion.
    private void SetDefaultEmotion()
    {
        currentEmotion = _neutralEmotion;
        currentEmotion.RegisterEffect();
        _emotionStateEventChannelSO.RaiseEvent(currentEmotion.GetCurrentEmotion());
    }

    // Main method to change emotion.
    public void ChangeEmotion(EmotionState emotion)
    {
        if (currentEmotion == null)
        {
            SetDefaultEmotion();
        }

        if (currentEmotion.GetCurrentEmotion() == emotion)
        {
            Debug.LogWarning("Already in the requested emotion state.");
            return;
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

        _emotionStateEventChannelSO.RaiseEvent(currentEmotion.GetCurrentEmotion());

        currentEmotion.RegisterEffect();
    }

    /*
    @param inDamage: The damage taken by the character.
    @param emotionState: The emotion state of the opponent.
    */
    public float GetHit(float inDamage, EmotionState emotionState)
    {
        float finalDamage = inDamage;

        // Check if the opposed emotion matches the current emotion state.
        if (currentEmotion.GetCurrentEmotion() != EmotionState.Neutral
            && emotionState != EmotionState.Neutral
            && (currentEmotion is EffectEmotionBase effectEmotionBase)
            && (effectEmotionBase.GetOpposedEmotion() == emotionState))
        {
            // if (currentEmotion.GetCurrentEmotion() != EmotionState.Neutral)
            {
                // Increase damage taken by 50%.
                finalDamage += inDamage * (GameConfig.OpposedEmotionIncDam / 100f);
            }

        }

        // Apply DEF to the final damage.
        finalDamage -= _character.charStatSO.GetStat(CharStat.DEF);

        return finalDamage;

    }


    // Test
    public void Change2JoyEmotion()
    {
        ChangeEmotion(EmotionState.Joy);
    }
    public void Change2SorrowEmotion()
    {
        ChangeEmotion(EmotionState.Sorrow);
    }
    public void Change2AngerEmotion()
    {
        ChangeEmotion(EmotionState.Anger);
    }
    public void Change2FearEmotion()
    {
        ChangeEmotion(EmotionState.Fear);
    }
    public void Change2NeutralEmotion()
    {
        ChangeEmotion(EmotionState.Neutral);
    }
}
