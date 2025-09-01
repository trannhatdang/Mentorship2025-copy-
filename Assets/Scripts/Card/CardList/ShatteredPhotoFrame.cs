/*
CREATED BY: Son
DATE: 2025-07-28
DESCRIPTION: ShatteredPhotoFrame class that inherits from CardBase.
This class implements the effect logic for the ShatteredPhotoFrame card.
*/
using CustomObjectPool;
using UnityEngine;

public class ShatteredPhotoFrame : CardBase
{
    public ShatteredPhotoFrame(CardInfoSO cardInfo) : base(cardInfo)
    {
    }
    public override CardInfoSO GetEffect()
    {
        base.GetEffect();        
        playableListInforSO.player.isUsedCard = true;

        if (!_playerCardEffectController)
        {
            Debug.LogError("Player Card Effect Controller is not assigned in ShatteredPhotoFrame card.");
        }
        if (!_enemyCardEffectController)
        {
            Debug.LogError("Enemy Card Effect Controller is not assigned in ShatteredPhotoFrame card.");
        }

        // Lock both player's and enemy's emotions
        _playerCardEffectController.AddEffect(new EmotionLock(cardInfo.emotionChange, (int) cardInfo.specialEffectRounds));
        _enemyCardEffectController.AddEffect(new EmotionLock(cardInfo.emotionChange, (int) cardInfo.specialEffectRounds));

        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);
        return this.cardInfo;
    }
}
