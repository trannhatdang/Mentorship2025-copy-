using System.Collections.Generic;
using DG.Tweening.Core.Easing;
using UnityEngine;

public class FlashBack : CardBase
{
    [SerializeField] AudioClipSO[] _cardSelectAudioList;
    public FlashBack(CardInfoSO cardInfo) : base(cardInfo)
    {
    }

    public override CardInfoSO GetEffect()
    {
        playableListInforSO.player.isUsedCard = true;
        base.GetEffect();

        // Get last round data
        float dmgTakenLastRound = playableListInforSO.player.GetDataLog(PlayerDataLog.DamageTakenLastRound);
        EmotionState emotionLastRound = playableListInforSO.player.LastRoundEmotion;

        // Set the _cardSelectSFX based on the last round's emotion
        // (NOTE: ENSURE THAT THE INDEX IN THE LIST GOES TOGETHER WITH THE INDEX IN THE EmotionState's enum)
        // switch (emotionLastRound)
        // {
        //     case EmotionState.Joy:
        //         _cardSelectSFX = _cardSelectAudioList[(int)EmotionState.Joy];
        //         break;
        //     case EmotionState.Sorrow:
        //         _cardSelectSFX = _cardSelectAudioList[(int)EmotionState.Sorrow];
        //         break;
        //     case EmotionState.Anger:
        //         _cardSelectSFX = _cardSelectAudioList[(int)EmotionState.Anger];
        //         break;
        //     case EmotionState.Fear:
        //         _cardSelectSFX = _cardSelectAudioList[(int)EmotionState.Fear];
        //         break;
        //     default:
        //         _cardSelectSFX = _cardSelectAudioList[(int)EmotionState.Neutral];
        //         break;
        // }

        // Update both data and UI
        playableListInforSO.player.GetEmotionHandler().ChangeEmotion(emotionLastRound);
        playableListInforSO.player.hpInforSO.OnChangeHPEvent?.Invoke(playableListInforSO.player.hpInforSO.currentHP + dmgTakenLastRound);
        playableListInforSO.player.hpInforSO.OnEndChangeHPEvent?.Invoke();

        // Update the card info's emotion
        this.cardInfo.emotionChange = emotionLastRound;

        // Add for synergy
        SynergyManager.Instance.RegisterCard(cardInfo);

        //Debug
        Debug.Log($"Flash Back: Player's HP and Emotion have been reverted to last round. HP: {playableListInforSO.player.hpInforSO.currentHP}, Emotion: {emotionLastRound}");
        return this.cardInfo;
    }
}
