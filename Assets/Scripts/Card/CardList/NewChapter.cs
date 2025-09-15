using UnityEngine;
using Cysharp.Threading.Tasks;
public class NewChapter : CardBase
{
    public NewChapter(CardInfoSO cardInfo) : base(cardInfo)
    {

    }

    public override CardInfoSO GetEffect()
    {
        base.GetEffect();
        if (cardContainer == null)
        {
            Debug.LogWarning("<NewChapter>: cardContainer is null. Cannot draw a card.");
            return this.cardInfo;
        }
        _ = EffectHelper();
        return this.cardInfo;
    }

    private async UniTask EffectHelper()
    {
        Debug.Log("<NewChapter>: Effect activated. Drawing 1 card.");
        await cardContainer.ClearHandAndRedraw();
        return;
    }
}
