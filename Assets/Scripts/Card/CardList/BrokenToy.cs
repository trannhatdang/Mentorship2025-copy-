/*
CREATED BY: Son
DATE: 2025-07-28
DESCRIPTION: BrokenToy class that inherits from CardBase.
This class implements the effect logic for the BrokenToy card.
*/
using CustomObjectPool;
using UnityEngine;

public class BrokenToy : CardBase
{
    public BrokenToy(CardInfoSO cardInfo) : base(cardInfo)
    {
    }

    public override CardInfoSO GetEffect()
    {
        base.GetEffect();
        playableListInforSO.player.isUsedCard = true;
        
        // Apply the card effect for UI
        // onUseCardUIEventChannel.EventChannel?.Invoke(); // Notify that the card is used
    
       
        // Change the player's emotion to Sorrow
        // The UI is handler by the EmotionHandler also
        playableListInforSO.player.GetEmotionHandler().Change2SorrowEmotion();

        // Increase DF by 20% (moved into SetStatWithRounds)
        // playableListInforSO.player.charStatSO.SetStat(CharStat.DEF, playableListInforSO.player.charStatSO.GetStat(CharStat.DEF) * cardInfo.defBoost.percentAmount / 100f);
        // Sign into temporary stat boosts
        // playableListInforSO.player.charStatSO.SetStatWithRounds(CharStat.DEF, playableListInforSO.player.charStatSO.GetStat(CharStat.DEF) * cardInfo.defBoost.percentAmount / 100f, cardInfo.defBoost.numberOfRounds);
        if (!_playerCardEffectController)
        {
            Debug.LogError("Player Card Effect Controller is not assigned in BrokenToy card.");
        }
        _playerCardEffectController.AddEffect(new StatBoost(CharStat.DEF, playableListInforSO.player.charStatSO.GetStat(CharStat.DEF) * cardInfo.defBoost.percentAmount / 100f, BoostType.Flat, (int) cardInfo.defBoost.numberOfRounds));
        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);
        return this.cardInfo;
    }
}

