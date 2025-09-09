using UnityEngine;

public class EnemyIconController : BaseIconController
{
    [SerializeField] private CardEffectEventChannel enemyReceivedEffectEventChannel;
    [SerializeField] private GameObject sharedEffectDetailPanel;
    private void OnEnable()
    {
        enemyReceivedEffectEventChannel.eventChannel += OnEnemyReceivedEffect;
    }
    private void OnDisable()
    {
        enemyReceivedEffectEventChannel.eventChannel -= OnEnemyReceivedEffect;
    }
    
    public void OnEnemyReceivedEffect(ICardEffect effect)
    {
        // Handle the received effect and update the corresponding icon
        GameObject createdIcon = null;
        if (effect is HPChange hpChange)
        {
            createdIcon = Instantiate(joyIcon, transform, false);
        }
        else if (effect is EmotionLock emotionLock)
        {
            switch (emotionLock.lockedEmotion)
            {
                case EmotionState.Joy:
                    createdIcon = Instantiate(joyIcon, transform, false);
                    break;
                case EmotionState.Anger:
                    createdIcon = Instantiate(angerIcon, transform, false);
                    break;
                case EmotionState.Sorrow:
                    createdIcon = Instantiate(sorrowIcon, transform, false);
                    break;
                case EmotionState.Fear:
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
                    createdIcon = Instantiate(angerIcon, transform, false);
                    break;
                case CharStat.Crit:
                    createdIcon = Instantiate(angerIcon, transform, false);
                    break;
                case CharStat.DEF:
                    createdIcon = Instantiate(sorrowIcon, transform, false);
                    break;
                case CharStat.Dodge:
                    createdIcon = Instantiate(fearIcon, transform, false);
                    break;
                default:
                    Debug.LogWarning("Unknown stat type");
                    break;
            }
        }
        createdIcon?.GetComponent<BaseEffectIcon>()?.Init(effect);
        createdIcon?.GetComponent<BaseEffectIcon>()?.SetEffectDetailPanel(sharedEffectDetailPanel);
    }
}
