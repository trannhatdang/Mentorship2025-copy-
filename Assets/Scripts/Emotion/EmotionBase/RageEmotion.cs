using UnityEngine;
using Cysharp.Threading.Tasks;
public class RageEmotion : EmotionBase
{
    [SerializeField] private EmotionStateEventChannelSO _onSpecialEmotionEndEventSO;
    [SerializeField] private PlayableListInforSO _playableListInforSO;
    // Rage inflicts 0.25% max HP of opponent.
    private float _damMultiplier = 0.25f;

    // Rage has 30% of hitting myself.
    private float _tradeoffRate = 0.3f;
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
        }
        else
        {
            myselfChar = _playableListInforSO.enemy;
            opponentChar = _playableListInforSO.player;
        }
        float damage = opponentChar.hpInforSO.maxHP * _damMultiplier;

        float rate = Random.Range(0f, 1f);

        // Hit myself.
        if (rate < _tradeoffRate)
        {
            myselfChar.GetHit(damage, EmotionState.Rage);
        }
        else // Hit opponent.
        {
            float curAtkStat = myselfChar.charStatSO.GetStat(CharStat.ATK);
            myselfChar.charStatSO.SetStat(CharStat.ATK, damage, init: true);
            myselfChar.Attack();
            await UniTask.Delay(100);
            myselfChar.charStatSO.SetStat(CharStat.ATK, curAtkStat, init: true);
        }
        
    }
    
}
