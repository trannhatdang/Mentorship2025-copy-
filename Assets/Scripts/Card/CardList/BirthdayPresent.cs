/*
CREATED BY: Son
DATE: 2025-07-28
DESCRIPTION: BirthdayPresent class that inherits from CardBase.
This class implements the effect logic for the BirthdayPresent card.
*/
using Cysharp.Threading.Tasks;
using CustomObjectPool;
using UnityEngine;

public class BirthdayPresent : CardBase
{
    public BirthdayPresent(CardInfoSO cardInfo) : base(cardInfo)
    {
    }
    public override CardInfoSO GetEffect()
    {
        base.GetEffect();
        
        float random = Random.Range(0f, 1f);
        if (random <= 0.5f)
        {
            // Increase ATK by a percentage for 1 round
            _playerCardEffectController.AddEffect(new StatBoost(CharStat.ATK, cardInfo.atkBoost.percentAmount, BoostType.Percentage, 1));
            Debug.Log("<BirthdayPresent>: Applied. Player's ATK increased by " + cardInfo.atkBoost.percentAmount + "% for 1 round." );
        }
        else
        {
            // Increase DEF by a percentage for 1 round
            _playerCardEffectController.AddEffect(new StatBoost(CharStat.DEF, cardInfo.defBoost.percentAmount, BoostType.Percentage, 1, roundAdjustmentForTurnOrder: true));
            Debug.Log("<BirthdayPresent>: Applied. Player's DEF increased by " + cardInfo.defBoost.percentAmount + "% for 1 round.");
        } 

        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);

        // Change the player's emotion to Joy
        // The UI is handler by the EmotionHandler also
        if(!SynergyManager.Instance.isSpecialEmotion) playableListInforSO.player.GetEmotionHandler().Change2JoyEmotion();

        return this.cardInfo;
    }
}

