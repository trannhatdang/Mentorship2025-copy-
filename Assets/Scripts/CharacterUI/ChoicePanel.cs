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
    [SerializeField] private VoidEventChannelSO _playerBeginTurnEventSO;
    private ChoicePanelState _currentState = ChoicePanelState.Neutral;
    [SerializeField] private GameObject _neutralGB;
    [SerializeField] private GameObject _choosingCardGB;
    [SerializeField] private GameObject _choiceContainer;
    [SerializeField] private GameObject _atkButton;

    // Ref in Player class.
    [SerializeField] private BoolEventChannelSO _activeChoicePanelEventSO;
    private int _choosingHiddenPos = -449;
    private int _choosingShownPos = 85;
    private int _neutralShownPos = 0;
    private int _neutralHiddenPos = -213;
    private void OnEnable()
    {
        _activeChoicePanelEventSO.EventChannel += SetActiveChoicePanel;
        _playableListInforSO.player.OnATKEnd += InactiveAtkButton;
        _playerBeginTurnEventSO.EventChannel += ActiveAtkButton;
    }
    private void OnDisable()
    {
        _activeChoicePanelEventSO.EventChannel -= SetActiveChoicePanel;
        _playableListInforSO.player.OnATKEnd -= InactiveAtkButton;
        _playerBeginTurnEventSO.EventChannel -= ActiveAtkButton;
    }
    private void Start()
    {
        _currentState = ChoicePanelState.Neutral;
        SetActiveChoicePanel(false);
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

    private void SetActiveChoicePanel(bool val)
    {
        _choiceContainer.SetActive(val);
    }
    private void InactiveAtkButton()
    {
        Vector3 initAtkButtonScale = _atkButton.transform.localScale;
        _atkButton.transform.DOScale(_atkButton.transform.localScale + Vector3.one, 0.2f)
        .SetEase(Ease.InOutQuad)
        .OnComplete(() =>
        {
            _atkButton.transform.DOShakeRotation(0.2f, strength: new Vector3(0, 0, 2)).SetEase(Ease.InOutSine);
            _atkButton.transform.DOScale(Vector3.zero, 0.25f).SetEase(Ease.InOutQuart)
            .OnComplete(() =>
            {
                _atkButton.SetActive(false);
                _atkButton.transform.localScale = initAtkButtonScale;
            });
        });
    }
    private void ActiveAtkButton()
    {

        _atkButton.SetActive(true);
    }
}
