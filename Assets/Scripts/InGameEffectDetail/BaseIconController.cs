using Unity.VisualScripting;
using UnityEngine;

public abstract class BaseIconController : MonoBehaviour
{
    [Header("Emotion Icon Prefabs")]
    [SerializeField] protected GameObject joyIcon;
    [SerializeField] protected GameObject angerIcon;
    [SerializeField] protected GameObject sorrowIcon;
    [SerializeField] protected GameObject fearIcon;
    [SerializeField] protected GameObject atkBuffIcon;
    [SerializeField] protected GameObject defBuffIcon;
    [SerializeField] protected GameObject critBuffIcon;
    [SerializeField] protected GameObject atkDebuffIcon;
    [SerializeField] protected GameObject defDebuffIcon;
    [SerializeField] protected GameObject critDebuffIcon;
    [SerializeField] protected GameObject bannedAttackIcon;
    [SerializeField] protected GameObject hpChangeIcon;
    [SerializeField] protected GameObject bloodLossIcon;

    [SerializeField] protected GameObject sharedEffectDetailPanel;
    
    protected void OnReceivedEffect(ICardEffect effect)
    {
        Debug.Log("Playable received effect: " + effect.ToStringEffect());
        // Handle the received effect and update the corresponding icon
        GameObject createdIcon = null;
        if (effect is HPChange hpChange)
        {
            if (hpChange.value >= 0) createdIcon = Instantiate(hpChangeIcon, transform, false);
            else createdIcon = Instantiate(bloodLossIcon, transform, false);
        }
        else if (effect is EmotionLock emotionLock)
        {
            switch (emotionLock.lockedEmotion)
            {
                case EmotionState.Joy or EmotionState.Euphoria:
                    createdIcon = Instantiate(joyIcon, transform, false);
                    break;
                case EmotionState.Anger or EmotionState.Rage:
                    createdIcon = Instantiate(angerIcon, transform, false);
                    break;
                case EmotionState.Sorrow or EmotionState.Despair:
                    createdIcon = Instantiate(sorrowIcon, transform, false);
                    break;
                case EmotionState.Fear or EmotionState.Paranoia:
                    createdIcon = Instantiate(fearIcon, transform, false);
                    break;
                default:
                    Debug.LogWarning("Unknown emotion state");
                    break;
            }
        }
        else if (effect is StatBoost statBoost)
        {
            switch (statBoost.stat)
            {
                case CharStat.ATK:
                    if (statBoost.value < 0)
                        createdIcon = Instantiate(atkDebuffIcon, transform, false);
                    else
                        createdIcon = Instantiate(atkBuffIcon, transform, false);
                    break;
                case CharStat.Crit:
                    if (statBoost.value < 0)
                        createdIcon = Instantiate(critDebuffIcon, transform, false);
                    else
                        createdIcon = Instantiate(critBuffIcon, transform, false);
                    break;
                case CharStat.DEF:
                    if (statBoost.value < 0)
                        createdIcon = Instantiate(defDebuffIcon, transform, false);
                    else
                        createdIcon = Instantiate(defBuffIcon, transform, false);
                    break;
                case CharStat.Dodge:
                    createdIcon = Instantiate(fearIcon, transform, false);
                    break;
                default:
                    Debug.LogWarning("Unknown boosted stat");
                    break;
            }
        }
        else if (effect is BannedAttack bannedAttack)
        {
            createdIcon = Instantiate(bannedAttackIcon, transform, false);
        }

        createdIcon?.GetComponent<BaseEffectIcon>()?.Init(effect);
        createdIcon?.GetComponent<BaseEffectIcon>()?.SetEffectDetailPanel(sharedEffectDetailPanel);
    }
}
