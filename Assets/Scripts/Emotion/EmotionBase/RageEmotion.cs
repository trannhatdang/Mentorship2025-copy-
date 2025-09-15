using UnityEngine;
using Cysharp.Threading.Tasks;
public class RageEmotion : AngerEmotion
{
    [SerializeField] private EmotionStateEventChannelSO _onSpecialEmotionEndEventSO;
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
        // emotionHandler.GetCharacter().Attack(); // Immediately attack again when rage is registered.
        // Player player = emotionHandler.GetCharacter() as Player;
        // player.cardEffectController.AddEffect(new SpecialEffect(SpecialEffectType.ReduceHP, 2, 10, BoostType.Flat, true, true));
    }
    public async override UniTask UnregisterEffect()
    {
        _onSpecialEmotionEndEventSO?.RaiseEvent(this.currentEmotion);
        await base.UnregisterEffect();
        // Player currentPlayer = emotionHandler.GetCharacter() as Player;
        // currentPlayer.cardEffectController.AddEffect(new EmotionLock(EmotionState.Neutral, 1));
        // float random = Random.Range(0f, 1f);
        // // 50% chance to take 10 damage when rage ends
        // if (random <= 0.5f)
        // {
        //     currentPlayer.cardEffectController.AddEffect(new HPChange(-10, BoostType.Flat, 2, isAppliedEachRound: true));
        // }
    }
}
