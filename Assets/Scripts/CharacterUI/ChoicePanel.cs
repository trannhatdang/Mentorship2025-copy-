using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UI;

public class ChoicePanel : MonoBehaviour
{
    [SerializeField] private PlayableListInforSO _playableListInforSO;
    [SerializeField] private VoidEventChannelSO _playerBeginTurnEventSO;
    [SerializeField] private GameObject _neutralGB;
    [SerializeField] private GameObject _choosingCardGB;
    [SerializeField] private GameObject _choiceContainer;
    [SerializeField] private GameObject _atkButton;
    private Button _atkButtonComponent;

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
        SetActiveChoicePanel(false);
        _atkButtonComponent = _atkButton?.GetComponent<Button>();
    }
    private void SetActiveChoicePanel(bool val)
    {
        _choiceContainer.SetActive(val);
    }
    private void InactiveAtkButton()
    {
        _atkButtonComponent.interactable = false;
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
	_atkButtonComponent.interactable = true;
        _atkButton.SetActive(true);
    }
}
