using CustomObjectPool;
using UnityEngine;

public class CreakInTheDark : CardBase
{
    public CreakInTheDark(CardInfoSO cardInfo) : base(cardInfo)
    {
    }

    public override CardInfoSO GetEffect()
    {
        base.GetEffect();
        playableListInforSO.player.isUsedCard = true;
        // Apply the card effect for UI
        // onUseCardUIEventChannel.EventChannel?.Invoke(); // Notify that the card is used
        
        // Change the player's emotion to Fear
        // The UI is handler by the EmotionHandler also
        playableListInforSO.player.GetEmotionHandler().Change2FearEmotion();

        // Increase Dodge by 35% (moved into SetStatWithRounds)
        // playableListInforSO.player.charStatSO.SetStat(CharStat.Dodge, playableListInforSO.player.charStatSO.GetStat(CharStat.Dodge) * cardInfo.dodgeBoost.percentAmount / 100f);
        // Sign into temporary stat boosts
        // playableListInforSO.player.charStatSO.SetStatWithRounds(CharStat.Dodge, playableListInforSO.player.charStatSO.GetStat(CharStat.Dodge) * cardInfo.dodgeBoost.percentAmount / 100f, cardInfo.dodgeBoost.numberOfRounds);
        if (!_enemyCardEffectController)
        {
            Debug.LogError("Enemy Card Effect Controller is not assigned in CreakInTheDark card.");
        }
        _playerCardEffectController.AddEffect(new StatBoost(CharStat.Dodge, playableListInforSO.player.charStatSO.GetStat(CharStat.Dodge) * cardInfo.dodgeBoost.percentAmount / 100f, BoostType.Flat, (int) cardInfo.dodgeBoost.numberOfRounds));
        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);
        return this.cardInfo;
    }
}