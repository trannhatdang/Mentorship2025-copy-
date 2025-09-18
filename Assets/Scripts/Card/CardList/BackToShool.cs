using UnityEngine;
using Cysharp.Threading.Tasks;
public class BackToShool : CardBase
{
    public BackToShool(CardInfoSO cardInfo) : base(cardInfo)
    {

    }

    public override CardInfoSO GetEffect()
    {
        base.GetEffect();
        if (cardContainer == null)
        {
            return this.cardInfo;
        }
        _ = EffectHelper();
        
        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);

        // Change the player's emotion to Joy
        // The UI is handler by the EmotionHandler also
        if(!SynergyManager.Instance.isSpecialEmotion) playableListInforSO.player.GetEmotionHandler().Change2JoyEmotion();

        return this.cardInfo;
    }

    private async UniTask EffectHelper()
    {
        await cardContainer.ClearHandAndRedraw();
        return;
    }
}
