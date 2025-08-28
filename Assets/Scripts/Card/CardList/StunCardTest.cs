using UnityEngine;

public class StunCardTest : CardBase
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public StunCardTest(CardInfoSO cardInfo) : base(cardInfo)
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public override CardInfoSO GetEffect()
    {
        if (!_enemyCardEffectController)
        {
            Debug.LogError("Enemy Card Effect Controller is not assigned in StunCardTest card.");
        }
        _enemyCardEffectController.AddEffect(new SpecialEffect(SpecialEffectType.Stun, 2));
        return cardInfo;
    }
}
