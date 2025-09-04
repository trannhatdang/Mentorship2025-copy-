using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class EmotionHandler : MonoBehaviour
{
    [Header("Character")]
    [SerializeField] protected CharacterBase character;

    [Header("Emotions")]
    [SerializeField] protected JoyEmotion joyEmotion;
    [SerializeField] protected SorrowEmotion sorrowEmotion;
    [SerializeField] protected AngerEmotion angerEmotion;
    [SerializeField] protected FearEmotion fearEmotion;
    [SerializeField] protected NeutralEmotion neutralEmotion;

    // Ref in CharPanelUI.
    public EmotionStateEventChannelSO emotionStateEventChannelSO;
    public EmotionBase currentEmotion { get; private set; }
    public EmotionState previousEmotion {get; private set;}
    protected virtual void Start()
    {
        SetDefaultEmotion();
    }
    protected virtual void OnEnable()
    {
        // character.OnHitEvent += GetHit;
    }
    protected virtual void OnDisable()
    {
        // character.OnHitEvent -= GetHit;
    }

    public CharacterBase GetCharacter()
    {
        return character;
    }



    // If currentEmotion is null, set it to default NeutralEmotion.
    protected virtual void SetDefaultEmotion()
    {
        currentEmotion = neutralEmotion;
        currentEmotion.RegisterEffect();
        emotionStateEventChannelSO.RaiseEvent(currentEmotion.GetCurrentEmotion());
    }

    // Main method to change emotion.
    public async virtual void ChangeEmotion(EmotionState emotion)
    {
        if (currentEmotion == null)
        {
            SetDefaultEmotion();
        }

        // if (currentEmotion.GetCurrentEmotion() == emotion)
        // {
        //     Debug.LogWarning("Already in the requested emotion state.");
        //     return;
        // }
        if (character is Player player)
        {
            player.LastRoundEmotion = currentEmotion.GetCurrentEmotion();
        }

        previousEmotion = currentEmotion.GetCurrentEmotion();
        // if (previousEmotion != emotion)
        {
            currentEmotion.UnregisterEffect();

            bool isPlayer = character is Player ? true : false;
            switch (emotion)
            {
                case EmotionState.Joy:
                    currentEmotion = joyEmotion;

                    break;
                case EmotionState.Sorrow:
                    currentEmotion = sorrowEmotion;

                    break;
                case EmotionState.Anger:
                    currentEmotion = angerEmotion;

                    break;
                case EmotionState.Fear:
                    currentEmotion = fearEmotion;

                    break;
                case EmotionState.Neutral:
                    currentEmotion = neutralEmotion;
                    break;
                default:
                    Debug.LogWarning("Unknown emotion state.");
                    return;
            }


            // Notify UI about the emotion change.
            emotionStateEventChannelSO.RaiseEvent(currentEmotion.GetCurrentEmotion());

            ChangeBgMusic();
            if (emotion != EmotionState.Neutral && emotion != EmotionState.None && previousEmotion != emotion)
                await UniTask.Delay(TimeSpan.FromSeconds(EmotionPopupInfoEvent.RaiseEvent(currentEmotion.GetCurrentEmotion(), isPlayer) + 0.2f));
            currentEmotion.RegisterEffect();
            Debug.Log($"<EmotionHandler.cs>: {character.name} changed emotion to {currentEmotion.GetCurrentEmotion()}");
        }


    }

    /*
    @param inDamage: The damage taken by the character.
    @param emotionState: The emotion state of the opponent.
    */
    public virtual float GetHit(float inDamage, EmotionState emotionState)
    {
        float finalDamage = inDamage;

        // Check if the opposed emotion matches the current emotion state.
        // if (currentEmotion.GetCurrentEmotion() != EmotionState.Neutral
        //     && emotionState != EmotionState.Neutral
        //     && (currentEmotion is EffectEmotionBase effectEmotionBase)
        //     && (effectEmotionBase.GetOpposedEmotion() == emotionState))
        // {


        //     // Double damage taken 
        //     finalDamage += inDamage * (GameConfig.OpposedEmotionIncDam / 100f);


        // }
        return finalDamage;
    }


    // Test
    public void Change2JoyEmotion()
    {
        if (character is Player player)
        {
            player.LastRoundEmotion = currentEmotion.GetCurrentEmotion();
        }
        ChangeEmotion(EmotionState.Joy);
        ChangeBgMusic();
    }
    public void Change2SorrowEmotion()
    {
        if (character is Player player)
        {
            player.LastRoundEmotion = currentEmotion.GetCurrentEmotion();
        }
        ChangeEmotion(EmotionState.Sorrow);
        ChangeBgMusic();
    }
    public void Change2AngerEmotion()
    {
        if (character is Player player)
        {
            player.LastRoundEmotion = currentEmotion.GetCurrentEmotion();
        }
        ChangeEmotion(EmotionState.Anger);
        ChangeBgMusic();
    }
    public void Change2FearEmotion()
    {
        if (character is Player player)
        {
            player.LastRoundEmotion = currentEmotion.GetCurrentEmotion();
        }
        ChangeEmotion(EmotionState.Fear);
        ChangeBgMusic();
    }
    public void Change2NeutralEmotion()
    {
        if (character is Player player)
        {
            player.LastRoundEmotion = currentEmotion.GetCurrentEmotion();
        }
        ChangeEmotion(EmotionState.Neutral);
        ChangeBgMusic();
    }

    // (DEPRECATED UPDATE IN 3/9/2025)
    private void ChangeBgMusic()
    {
        // Change the background music
        // if (AudioTrigger.Instance != null && (character is Player || character is PlayerTutorial))
        // {
        //     AudioTrigger.Instance.TriggerAudio(currentEmotion.GetCurrentEmotion());
        // }
    }
}
