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

    [SerializeField] protected EuphoriaEmotion euphoriaEmotion;
    [SerializeField] protected DespairEmotion despairEmotion;
    [SerializeField] protected RageEmotion rageEmotion;
    [SerializeField] protected ParanoiaEmotion paranoiaEmotion;


    [Header("UI Events")]
    // Ref in CharPanelUI.
    public EmotionStateEventChannelSO emotionStateEventChannelSO;
    public BoolEventChannelSO onHoverAvtPanelEventSO;

    public EmotionBase currentEmotion { get; private set; }
    public EmotionState previousEmotion { get; private set; }

    
    protected virtual void Start()
    {
        SetDefaultEmotion();
    }
    protected virtual void OnEnable()
    {
        onHoverAvtPanelEventSO.EventChannel += OnHoverAvtPanel;
    }
    protected virtual void OnDisable()
    {
        onHoverAvtPanelEventSO.EventChannel -= OnHoverAvtPanel;
    }

    public CharacterBase GetCharacter()
    {
        return character;
    }



    // If currentEmotion is null, set it to default NeutralEmotion.
    protected virtual void SetDefaultEmotion()
    {
        currentEmotion = neutralEmotion;
        _ = currentEmotion.RegisterEffect();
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
            await currentEmotion.UnregisterEffect();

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
                    Debug.LogWarning("Unknown emotion state.");
                    return;
            }


            // Notify UI about the emotion change.
            emotionStateEventChannelSO.RaiseEvent(currentEmotion.GetCurrentEmotion());

            if (emotion != EmotionState.Neutral && emotion != EmotionState.None)
            {
                bool hasEffect = previousEmotion != emotion ? true : false;

                // This includes calling registerEffect of currentEmotion.
                await UniTask.Delay(TimeSpan.FromSeconds(EmotionPopupInfoEvent.RaiseEvent(currentEmotion, isPlayer, hasEffect) + 0.5f));
            }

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
    }
    public void Change2SorrowEmotion()
    {
        if (character is Player player)
        {
            player.LastRoundEmotion = currentEmotion.GetCurrentEmotion();
        }
        ChangeEmotion(EmotionState.Sorrow);
    }
    public void Change2AngerEmotion()
    {
        if (character is Player player)
        {
            player.LastRoundEmotion = currentEmotion.GetCurrentEmotion();
        }
        ChangeEmotion(EmotionState.Anger);
    }
    public void Change2FearEmotion()
    {
        if (character is Player player)
        {
            player.LastRoundEmotion = currentEmotion.GetCurrentEmotion();
        }
        ChangeEmotion(EmotionState.Fear);
    }
    public void Change2NeutralEmotion()
    {
        if (character is Player player)
        {
            player.LastRoundEmotion = currentEmotion.GetCurrentEmotion();
        }
        ChangeEmotion(EmotionState.Neutral);
    }


    private void OnHoverAvtPanel(bool isActive = true)
    {
        if (isActive) EmotionInforHoverEvent.RaiseActiveEvent(this);
        else EmotionInforHoverEvent.RaiseInactiveEvent();
    }
}
