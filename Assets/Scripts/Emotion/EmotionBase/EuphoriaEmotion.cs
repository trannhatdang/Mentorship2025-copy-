/*
Euphoria Emotion Class
Inherits from JoyEmotion. This is a special state of Joy.
*/
using Cysharp.Threading.Tasks;
using UnityEngine;

public class EuphoriaEmotion : EmotionBase
{
    [SerializeField] private EmotionStateEventChannelSO _onSpecialEmotionEndEventSO;
    [SerializeField] private PlayableListInforSO _playableListInforSO;
    // ------------ properties ------------

    // Euphoria steals 30% of enemy's current hp to heals hp of player.
    private float _stollenHealAmount = 0.3f;

    // Trade-off: decreases 50% DEF in 2 rounds;
    private float _tradeoffDefAmount = 0.5f;
    private int _tradeoffRound = 2;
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

        // Define player, opponent;
        CharacterBase myselfChar, opponentChar;
        if (emotionHandler.GetCharacter() is Player)
        {
            myselfChar = _playableListInforSO.player;
            opponentChar = _playableListInforSO.enemy;

            (myselfChar as Player).cardEffectController.AddEffect(
                new StatBoost(CharStat.DEF
                , myselfChar.charStatSO.GetStat(CharStat.DEF) * -_tradeoffDefAmount
                , BoostType.Flat, _tradeoffRound));
        }
        else
        {
            myselfChar = _playableListInforSO.enemy;
            opponentChar = _playableListInforSO.player;
        }

        // Steals HP and then heals HP.
        float amount = opponentChar.hpInforSO.currentHP * _stollenHealAmount;
        opponentChar.hpInforSO.OnChangeHPEvent(-amount);
        myselfChar.hpInforSO.OnChangeHPEvent(amount);

        CamShakeEvent.RaiseEvent(0.5f, 0.5f, true);
        SynergyManager.Instance.isSpecialEmotion = false;
    }

}
