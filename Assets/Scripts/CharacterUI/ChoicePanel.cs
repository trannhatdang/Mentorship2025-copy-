using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;
using System.Linq;


public enum ChoicePanelState
{
    Neutral,
    ChoosingCard
}
public class ChoicePanel : MonoBehaviour
{
    [SerializeField] private PlayableListInforSO _playableListInforSO;
    private ChoicePanelState _currentState = ChoicePanelState.Neutral;
    [SerializeField] private GameObject _neutralGB;
    [SerializeField] private GameObject _choosingCardGB;
    [SerializeField] private GameObject _choiceContainer;

    // Ref in Player class.
    [SerializeField] private BoolEventChannelSO _activeChoicePanelEventSO;
    private int _choosingHiddenPos = -449;
    private int _choosingShownPos = 85;
    private int _neutralShownPos = 0;
    private int _neutralHiddenPos = -213;
    private void OnEnable() {
        _activeChoicePanelEventSO.EventChannel += SetActiveChoicePanel;
    }
    private void OnDisable() {
        _activeChoicePanelEventSO.EventChannel -= SetActiveChoicePanel;
    }
    private void Start()
    {
        _currentState = ChoicePanelState.Neutral;
        _neutralGB.SetActive(false);
    }
    public void TurnOnNeutralChoiceMode()
    {
        _neutralGB.SetActive(true);
        (_neutralGB.transform as RectTransform).DOAnchorPosY(_neutralShownPos, .5f)
        .SetEase(Ease.InOutQuad);
    }
    public void TurnOffNeutralChoiceMode()
    {
        (_neutralGB.transform as RectTransform).DOAnchorPosY(_neutralHiddenPos, .25f)
        .OnComplete(() => _neutralGB.SetActive(false))
        .SetEase(Ease.InOutQuad);
    }

    public void EnterCardChoiceMode()
    {
        //SetTop(_rect, 953);
        _currentState = ChoicePanelState.ChoosingCard;
        (_neutralGB.transform as RectTransform).DOAnchorPosY(_neutralHiddenPos, .25f)
        .OnComplete(() => _neutralGB.SetActive(false))
        .SetEase(Ease.InOutQuad);

        _choosingCardGB.SetActive(true);
        (_choosingCardGB.transform as RectTransform).DOAnchorPosY(_choosingShownPos, .5f)
        .SetEase(Ease.InOutQuad);
    }

    public void ExitCardChoiceMode()
    {
        //SetTop(_rect, 865);
        _currentState = ChoicePanelState.Neutral;
        (_choosingCardGB.transform as RectTransform).DOAnchorPosY(_choosingHiddenPos, .25f)
        .OnComplete(() => _choosingCardGB.SetActive(false))
        .SetEase(Ease.InOutQuad);

        _neutralGB.SetActive(true);

        (_neutralGB.transform as RectTransform).DOAnchorPosY(_neutralShownPos, .5f)
        .SetEase(Ease.InOutQuad);
    }

    void SetLeft(RectTransform rt, float left)
    {
        //        rt.offsetMin = new Vector2(left, rt.offsetMin.y);

        DOTween.To(() => rt.offsetMax, x => rt.offsetMax = x, new Vector2(left, rt.offsetMax.y), 0.25f);
    }

    void SetRight(RectTransform rt, float right)
    {
        //rt.offsetMax = new Vector2(-right, rt.offsetMax.y);
        DOTween.To(() => rt.offsetMax, x => rt.offsetMax = x, new Vector2(-right, rt.offsetMax.y), 0.25f);
    }

    void SetTop(RectTransform rt, float top)
    {
        //rt.offsetMax = new Vector2(rt.offsetMax.x, -top);

        DOTween.To(() => rt.offsetMax, x => rt.offsetMax = x, new Vector2(rt.offsetMax.x, -top), 0.25f);
    }

    void SetBottom(RectTransform rt, float bottom)
    {
        //rt.offsetMin = new Vector2(rt.offsetMin.x, bottom);

        DOTween.To(() => rt.offsetMax, x => rt.offsetMax = x, new Vector2(rt.offsetMax.x, bottom), 0.25f);
    }

    /*
    This method applies the card effect to the player.
    It retrieves the emotion state from the card and applies it to the player's emotion handler.
    @param cardInfoSO: The CardInfoSO object containing the card information.
    */
    public void ApplyCardEffect(CardInfoSO cardInfoSO)
    {
        if (player == null || player.GetEmotionHandler() == null)
        {
            Debug.LogError("There is no player or emotion handler to apply the card effect to.");
            return;
        }

        EmotionState emotionState = this.GetEmotionStateFromCard(cardInfoSO);
        Debug.Log($"Applying card effect: {cardInfoSO.cardName} with emotion state: {emotionState}");
        player.GetEmotionHandler().ChangeEmotion(emotionState);


    }

    /*
    This method retrieves the emotion state from the card information, using the probabilities defined in the CardInfoSO.
    @param cardInfoSO: The CardInfoSO object containing the card information.
    */
    private EmotionState GetEmotionStateFromCard(CardInfoSO cardInfoSO)
    {
        if (!cardInfoSO)
        {
            Debug.LogError("CardInfoSO is null.");
            return EmotionState.Neutral;
        }
        return cardInfoSO.emotionChange;
    }
    // /*
    // This method applies the card effect to the player.
    // It retrieves the emotion state from the card and applies it to the player's emotion handler.
    // @param cardInfoSO: The CardInfoSO object containing the card information.
    // */
    // public void ApplyCardEffect(CardInfoSO cardInfoSO)
    // {
    //     EmotionState emotionState = this.GetEmotionStateFromCard(cardInfoSO);
    //     _playableListInforSO.player.GetEmotionHandler().ChangeEmotion(emotionState);

    // }

    // /*
    // This method retrieves the emotion state from the card information, using the probabilities defined in the CardInfoSO.
    // @param cardInfoSO: The CardInfoSO object containing the card information.
    // */
    // private EmotionState GetEmotionStateFromCard(CardInfoSO cardInfoSO)
    // {
    //     SortedDictionary<EmotionState, float> emotionStates = new SortedDictionary<EmotionState, float>();
    //     emotionStates.Add(EmotionState.Joy, cardInfoSO.chanceToJoy);
    //     emotionStates.Add(EmotionState.Sorrow, cardInfoSO.chanceToSorrow);
    //     emotionStates.Add(EmotionState.Anger, cardInfoSO.chanceToAnger);
    //     emotionStates.Add(EmotionState.Fear, cardInfoSO.chanceToFear);
    //     IOrderedEnumerable<KeyValuePair<EmotionState, float>> sortedEmotionStates = emotionStates.OrderByDescending(x => x.Value);
    //     // Debug.Log("CardInfoSo Details:");
    //     foreach (var emotion in sortedEmotionStates)
    //     {
    //         // Debug.Log($"Emotion: {emotion.Value}, Chance: {emotion.Key}");
    //         if (Utils.GetPercent(emotion.Value))
    //         {
    //             return emotion.Key;
    //         }
    //     }
    //     return EmotionState.Neutral;
    // }

    private void SetActiveChoicePanel(bool val)
    {
        _choiceContainer.SetActive(val);
    }
}
