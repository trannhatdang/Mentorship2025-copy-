/*
CREATED BY: Son
DATE: 2025-07-28
DESCRIPTION: FirstFight class that inherits from CardBase.
This class implements the effect logic for the FirstFight card.
*/
using CustomObjectPool;
using UnityEngine;

public class FirstFight : CardBase
{
    public FirstFight(CardInfoSO cardInfo) : base(cardInfo)
    {
    }
    public override CardInfoSO GetEffect()
    {
        base.GetEffect();    
        playableListInforSO.player.isUsedCard = true;

        if (!_playerCardEffectController)
        {
            Debug.LogError("<FirstFight>: Player Card Effect Controller is not assigned in FirstFight card.");
            return this.cardInfo;
        }
        if (!_enemyCardEffectController)
        {
            Debug.LogError("<FirstFight>: Enemy Card Effect Controller is not assigned in FirstFight card.");
            return this.cardInfo;
        }

        // Add an emotion lock in 2 rounds
        _playerCardEffectController.AddEffect(new EmotionLock(cardInfo.emotionChange, 2));
        _enemyCardEffectController.AddEffect(new EmotionLock(cardInfo.emotionChange, 2));

        // Register into the SynergyManager to check for synergies (consider this card as an Anger card)
        SynergyManager.Instance.RegisterCard(cardInfo);
        return this.cardInfo;
    }
}
