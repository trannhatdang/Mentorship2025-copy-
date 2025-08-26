using UnityEngine;

public class StunCardTest : CardBase
{
    [SerializeField] private SpecialEffectEventChannel _specialEffectEventChannel;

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
        _specialEffectEventChannel.RaiseEvent(new SpecialEffect(SpecialEffectType.Stun, 2));
        return cardInfo;
    }
}
