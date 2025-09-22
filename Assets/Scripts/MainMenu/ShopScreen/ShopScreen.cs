using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopScreen : MonoBehaviour
{
    [Header("Point")]
    [SerializeField] private InsightSO _pointSO;
    [SerializeField] private TextMeshProUGUI _curPointTxt;
    private int _needPoint = 500;

    [Header("Anim")]
    [SerializeField] private Animator _magicBallAnim;
    private int _useMagicBallTrigger = Animator.StringToHash("Used");
    private int _unusedMagicBallTrigger = Animator.StringToHash("Unused");
    [SerializeField] private Image _fade;

    [Header("Rewards")]
    [SerializeField] private RatioRewardListSO _rewards;

    [Header("View Ratio Screen")]
    [SerializeField] private RectTransform _viewRatioContent;
    [SerializeField] private GameObject _viewRatioObj;
    private float _recallDuration = 3f;

    [Header("Inventory")]
    [SerializeField] private InventorySO _inventorySO;
    [SerializeField] private AllCardsSO _allCardsSO;

    [Header("Audio")]
    [SerializeField] private AudioClipSO _recallAudioClipSO;
    [SerializeField] private PlayAudioEventSO _playAudioEventSO;
    private void Awake()
    {
        _rewards.Init();

        foreach (var rewardSO in _rewards.rewardList)
        {
            GameObject ratioObj = Instantiate(_viewRatioObj, _viewRatioContent);
            var obj = ratioObj.GetComponent<ViewRatioObj>();
            GameObject newRe = rewardSO.GetReward();
            obj.Init(newRe, rewardSO.ratio);
        }

    }
    private void OnEnable()
    {
        _fade.DOFade(0f, 0.01f);
        UpdateCurPoint();
    }
    private void UpdateCurPoint()
    {
        _curPointTxt.text = _pointSO.currentInsight.ToString();
        if (_pointSO.currentInsight < _needPoint)
        {
            _curPointTxt.color = Color.red;
        }
        else
        {
            _curPointTxt.color = Color.white;
        }
    }
    public async void Recall()
    {
        try
        {
            if (_pointSO.currentInsight < _needPoint)
            {
                return;
            }

            // Update curPoint UI.
            _pointSO.currentInsight -= _needPoint;
            UpdateCurPoint();

            // Play recall audio.
            _playAudioEventSO.RaiseEvent(_recallAudioClipSO);
            
            // Fade anim.
            float fadeDur = 1f;
            _fade.DOFade(0.85f, fadeDur);

            // Trigger magic ball anim.
            _magicBallAnim.SetTrigger(_useMagicBallTrigger);

            await UniTask.Delay(TimeSpan.FromSeconds(_recallDuration), cancellationToken: this.GetCancellationTokenOnDestroy());

            _magicBallAnim.SetTrigger(_unusedMagicBallTrigger);
            _fade.DOFade(0f, 0.01f);

	    var rewards = _rewards.ReceiveReward();

            RewardEvent.RaiseEvent(rewards, isDisplayed: true);
            _inventorySO.AddCard(_allCardsSO.GetCard(rewards.GetComponent<CardBase>()));
        }
        catch (OperationCanceledException) { }

    }
}
