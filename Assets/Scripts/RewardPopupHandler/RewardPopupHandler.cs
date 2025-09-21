using System;
using Cysharp.Threading.Tasks.Triggers;
using UnityEngine;
public static class RewardEvent
{
    public static Action<GameObject, bool> rewardAction;
    public static void RaiseEvent(GameObject obj = null, bool isDisplayed = true)
    {
        rewardAction?.Invoke(obj, isDisplayed);
    }
}
public class RewardPopupHandler : MonoBehaviour
{
    [SerializeField] private GameObject _rewardPanel;
    [SerializeField] private RewardContent _rewardContent;
    private void OnEnable() {
        RewardEvent.rewardAction += DisplayRewardPopup;
    }
    private void OnDisable() {
        RewardEvent.rewardAction -= DisplayRewardPopup;
    }
    private void Start() {
        _rewardPanel.SetActive(false);
    }
    private void DisplayRewardPopup(GameObject reward = null, bool isDisplayed = true)
    {
        if (reward != null)
        {
            reward.transform.SetParent(_rewardContent.transform);
            reward.transform.SetAsFirstSibling();
            (reward.transform as RectTransform).localScale = Vector3.one;
            (reward.transform as RectTransform).localPosition = Vector3.zero;
            reward.SetActive(true);
        }
        _rewardPanel.SetActive(isDisplayed);
        _rewardContent.ShowRewardContent(isDisplayed);
        transform.SetAsLastSibling();
    }

    // Used thru button of rewardPanel.
    public void TurnOffPanel()
    {
        DisplayRewardPopup(isDisplayed: false);
    }
}
