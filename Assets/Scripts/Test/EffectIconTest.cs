using UnityEngine;

public class EffectIconTest : MonoBehaviour
{
    public GameObject iconPanel;
    public GameObject joyIcon;
    public GameObject angerIcon;
    public GameObject sorrowIcon;
    public GameObject fearIcon;
    public GameObject sharedEffectDetailPanel;
    public void TestCreate()
    {
        ICardEffect effect = new HPChange(10, BoostType.Flat, 3);
        GameObject createdIcon = null;
        if (effect is HPChange hpChange)
        {
            createdIcon = Instantiate(joyIcon, iconPanel.GetComponent<Transform>(), false);
        }
        else if (effect is EmotionLock emotionLock)
        {
            switch (emotionLock.lockedEmotion)
            {
                case EmotionState.Joy:
                    createdIcon = Instantiate(joyIcon, iconPanel.GetComponent<Transform>(), false);
                    break;
                case EmotionState.Anger:
                    createdIcon = Instantiate(angerIcon, iconPanel.GetComponent<Transform>(), false);
                    break;
                case EmotionState.Sorrow:
                    createdIcon = Instantiate(sorrowIcon, iconPanel.GetComponent<Transform>(), false);
                    break;
                case EmotionState.Fear:
                    createdIcon = Instantiate(fearIcon, iconPanel.GetComponent<Transform>(), false);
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
                    createdIcon = Instantiate(angerIcon, iconPanel.GetComponent<Transform>(), false);
                    break;
                case CharStat.Crit:
                    createdIcon = Instantiate(angerIcon, iconPanel.GetComponent<Transform>(), false);
                    break;
                case CharStat.DEF:
                    createdIcon = Instantiate(sorrowIcon, iconPanel.GetComponent<Transform>(), false);
                    break;
                case CharStat.Dodge:
                    createdIcon = Instantiate(fearIcon, iconPanel.GetComponent<Transform>(), false);
                    break;
                default:
                    Debug.LogWarning("Unknown boosted stat");
                    break;
            }
        }
        createdIcon?.GetComponent<BaseEffectIcon>()?.Init(effect);
        createdIcon?.GetComponent<BaseEffectIcon>()?.SetEffectDetailPanel(sharedEffectDetailPanel);
    }

    public void EnemyTestCreate()
    {
        ICardEffect effect = new HPChange(10, BoostType.Flat, 3);
        GameObject createdIcon = null;
        if (effect is HPChange hpChange)
        {
            createdIcon = Instantiate(joyIcon, iconPanel.GetComponent<Transform>(), false);
        }
        else if (effect is EmotionLock emotionLock)
        {
            switch (emotionLock.lockedEmotion)
            {
                case EmotionState.Joy:
                    createdIcon = Instantiate(joyIcon, iconPanel.GetComponent<Transform>(), false);
                    break;
                case EmotionState.Anger:
                    createdIcon = Instantiate(angerIcon, iconPanel.GetComponent<Transform>(), false);
                    break;
                case EmotionState.Sorrow:
                    createdIcon = Instantiate(sorrowIcon, iconPanel.GetComponent<Transform>(), false);
                    break;
                case EmotionState.Fear:
                    createdIcon = Instantiate(fearIcon, iconPanel.GetComponent<Transform>(), false);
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
                    createdIcon = Instantiate(angerIcon, iconPanel.GetComponent<Transform>(), false);
                    break;
                case CharStat.Crit:
                    createdIcon = Instantiate(angerIcon, iconPanel.GetComponent<Transform>(), false);
                    break;
                case CharStat.DEF:
                    createdIcon = Instantiate(sorrowIcon, iconPanel.GetComponent<Transform>(), false);
                    break;
                case CharStat.Dodge:
                    createdIcon = Instantiate(fearIcon, iconPanel.GetComponent<Transform>(), false);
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
