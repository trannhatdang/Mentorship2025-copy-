using UnityEngine;

public class StartButton : MonoBehaviour
{
    // Ref in CharInBed class.
    [SerializeField] private VoidEventChannelSO _onStartButtonMainMenuEventSO;
    [SerializeField] private VoidEventChannelSO _onSleepEndEventSO;
    [SerializeField] GameObject _stageSelectGB;
    [SerializeField] private GameObject _fade;

    // Used thru button.
    void OnEnable()
    {
	    _onSleepEndEventSO.EventChannel += OpenStageSelect;
    }
    void OnDisable()
    {
	    _onSleepEndEventSO.EventChannel -= OpenStageSelect;
    }
    void OpenStageSelect()
    {
        _stageSelectGB.SetActive(true);
        _fade.SetActive(true);
        _stageSelectGB.transform.parent.SetAsLastSibling();
        transform.SetAsFirstSibling();
    }

    public void StartCombatScene()
    {
        _onStartButtonMainMenuEventSO.RaiseEvent();
        GameConfig.IsFirstGame = false;
    }
}
