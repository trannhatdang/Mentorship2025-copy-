using UnityEngine;
using Cysharp.Threading.Tasks;
public class ParanoiaEmotion : FearEmotion
{
    // ------------ properties ------------
    [SerializeField] private EmotionStateEventChannelSO _onSpecialEmotionEndEventSO;
    private float _dodgeBoost = 100f; // Paranoia causes 100% dodge rate
    private int _tradeOffEffectRound = 2;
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
        // 100% dodge.
        emotionHandler.GetCharacter().charStatSO.SetStat(CharStat.Dodge, _dodgeBoost, init: true);

        // Trade-off: can not attack.
        if (emotionHandler.GetCharacter() is Player player)
        {
            player.cardEffectController.AddEffect(new BannedAttack(player, _tradeOffEffectRound));
        }
        else
        {
            (emotionHandler.GetCharacter() as EnemyBase).cardEffectController.AddEffect(new BannedAttack(emotionHandler.GetCharacter(), _tradeOffEffectRound));
        }
        await UniTask.CompletedTask;

    }
    public async override UniTask UnregisterEffect()
    {
        emotionHandler.GetCharacter().charStatSO.SetStat(CharStat.Dodge, 0, init: true);
        await UniTask.CompletedTask;
    }
}
