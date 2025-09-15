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
    // private bool _isUnregistering = false;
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
        CharacterBase myselfChar = emotionHandler.GetCharacter() is Player ?
                                _playableListInforSO.player : _playableListInforSO.enemy;
        CharacterBase opponentChar = emotionHandler.GetCharacter() is Player ?
                                _playableListInforSO.enemy : _playableListInforSO.player;

        float amount = opponentChar.hpInforSO.currentHP * _stollenHealAmount;
        opponentChar.hpInforSO.OnChangeHPEvent(-amount);
        myselfChar.hpInforSO.OnChangeHPEvent(amount);
        CamShakeEvent.RaiseEvent(0.5f, 0.5f, true);
        
        // await base.RegisterEffect();
    }
    // public async override UniTask UnregisterEffect()
    // {
    //     if (_isUnregistering) return;
    //     _isUnregistering = true;
    //     await base.UnregisterEffect();
    //     // _onSpecialEmotionEndEventSO?.RaiseEvent(this.currentEmotion);
    //     _isUnregistering = false;
    // }
}
