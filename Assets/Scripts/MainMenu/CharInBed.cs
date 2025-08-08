using TMPro.EditorUtilities;
using UnityEngine;

public class CharInBed : MonoBehaviour
{
    private Animator _anim;
    private int _sleepState = Animator.StringToHash("Sleep");
    private int _awakeState = Animator.StringToHash("Awake");

    // Ref in StartButton class.
    [SerializeField] private VoidEventChannelSO _onStartButtonMainMenuEventSO;
    [SerializeField] private VoidEventChannelSO _onSleepEndEventSO;

    // Ref in StageSelect.
    [SerializeField] private VoidEventChannelSO _onCloseStageSelectEventSO;
    private void Awake()
    {
        _anim = GetComponent<Animator>();
    }
    private void OnEnable()
    {
        _onStartButtonMainMenuEventSO.EventChannel += Sleep;
        _onCloseStageSelectEventSO.EventChannel += WakeUp;
    }
    private void OnDisable()
    {
        _onStartButtonMainMenuEventSO.EventChannel -= Sleep;
        _onCloseStageSelectEventSO.EventChannel -= WakeUp;
    }
    private void Sleep()
    {
        _anim.SetTrigger(_sleepState);

        // In sleepAnim, it has an event handling loadScene logic by using class LoadSceneFunc.
    }
    public void OnSleepEnd()
    {
        _onSleepEndEventSO.RaiseEvent();
    }
    public void WakeUp()
    {
        _anim.SetTrigger(_awakeState);
    }
}
