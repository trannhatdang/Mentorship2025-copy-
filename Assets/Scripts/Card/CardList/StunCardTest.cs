using UnityEngine;

public class StunCardTest : CardBase
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   

    public StunCardTest(CardInfoSO cardInfo) : base(cardInfo)
    {

    }

 

    public override CardInfoSO GetEffect()
    {
        if (!_enemyCardEffectController)
        {
            Debug.LogError("Enemy Card Effect Controller is not assigned in StunCardTest card.");
        }
        base.GetEffect();
        _enemyCardEffectController.AddEffect(new SpecialEffect(SpecialEffectType.Stun, 2));
        return cardInfo;
    }
}
