/*
CREATED BY: Son
DATE: 2025-07-28
DESCRIPTION: FirstFight class that inherits from CardBase.
This class implements the effect logic for the FirstFight card.
*/
using CustomObjectPool;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class FirstFight : CardBase
{
    public FirstFight(CardInfoSO cardInfo) : base(cardInfo)
    {
    }
    public override CardInfoSO GetEffect()
    {
        base.GetEffect();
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
        // _playerCardEffectController.AddEffect(new EmotionLock(cardInfo.emotionChange, (int)cardInfo.specialEffectRounds));
        // _enemyCardEffectController.AddEffect(new EmotionLock(cardInfo.eEmotionChange, (int)cardInfo.specialEffectRounds));
        _ = EffectHelper();
        
        // Register into the SynergyManager to check for synergies (consider this card as an Anger card)
        SynergyManager.Instance.RegisterCard(cardInfo);
        return this.cardInfo;
    }

    private async UniTask EffectHelper()
    {
        // Change to Anger emotion
        _playerCardEffectController.AddEffect(new EmotionLock(cardInfo.emotionChange, (int)cardInfo.specialEffectRounds));
        await UniTask.Delay(1000);
        // Reduce enemy DEF for 3 rounds
        _enemyCardEffectController.AddEffect(new StatBoost(CharStat.DEF, cardInfo.eDefBoost.percentAmount, BoostType.Percentage, (int)cardInfo.specialEffectRounds, roundAdjustmentForTurnOrder: true));
    }
}
