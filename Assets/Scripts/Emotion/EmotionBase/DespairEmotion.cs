using Cysharp.Threading.Tasks;
using UnityEngine;

public class DespairEmotion : SorrowEmotion
{
    // ------------ properties ------------
    [SerializeField] private EmotionStateEventChannelSO _onSpecialEmotionEndEventSO;
    [SerializeField] private PlayableListInforSO _playerInfoListSO;
    // Trade-off: decreases 50% DEF in 2 rounds;
    private float _tradeoffAtkAmount = 0.5f;

    // Apply blood loss to opponent when getting hit.
    private float _bloodLossAmount = -15f;
    private int _bloodLossRound = 2;
    private int _tradeoffRound = 3;
    protected override void Awake()
    {
        emotionHandler = transform.parent.parent.GetComponent<EmotionHandler>();
        if (emotionHandler == null)
        {
            Debug.LogWarning("EmotionHandler not found in parent.");
        }
    }
    public async override UniTask RegisterEffect()
    {
        await base.RegisterEffect();
        _sharedDamRatio = 50f;
        (emotionHandler.GetCharacter() as Player).cardEffectController.AddEffect(
                new StatBoost(CharStat.ATK
                , emotionHandler.GetCharacter().charStatSO.GetStat(CharStat.ATK) * -_tradeoffAtkAmount
                , BoostType.Flat, _tradeoffRound));
    }
    public async override UniTask UnregisterEffect()
    {
        // _onSpecialEmotionEndEventSO?.RaiseEvent(this.currentEmotion);
        await base.UnregisterEffect();
        _sharedDamRatio = 30f;
    }
    public void ApplyBloodLossWhenGetHit()
    {
        if (emotionHandler.GetCharacter() is Player)
        {
            _playerInfoListSO.enemy.cardEffectController.AddEffect(new HPChange(_bloodLossAmount, BoostType.Percentage, _bloodLossRound, true));
        }
    }
}
