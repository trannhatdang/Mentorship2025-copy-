using UnityEngine;


public class ChoicePanel : MonoBehaviour
{
    [SerializeField] private GameObject _choiceContainer;
    [SerializeField] private CardContainer _cardContainer;
    [SerializeField] private PlayableListInforSO playableListInforSO;

    // Ref in Player class.
    [SerializeField] private BoolEventChannelSO _activeChoicePanelEventSO;
    private void OnEnable()
    {
        _activeChoicePanelEventSO.EventChannel += SetActiveChoicePanel;

    }
    private void OnDisable()
    {
        _activeChoicePanelEventSO.EventChannel -= SetActiveChoicePanel;
    }
    private void Start()
    {
        SetActiveChoicePanel(false);
    }
    private void SetActiveChoicePanel(bool val)
    {
        _choiceContainer.SetActive(val);
        _cardContainer.ActivateCardsInHand(val);
    }

    // Used thru end-turn button.
    public void OnClickEndChoice()
    {
        playableListInforSO.player.EndTurn();
    }
 
}
