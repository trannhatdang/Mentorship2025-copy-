using TMPro.EditorUtilities;
using UnityEngine;

public class CharInBed : MonoBehaviour
{
    private Animator _anim;
    private int _sleepState = Animator.StringToHash("Sleep");

    // Ref in StartButton class.
    [SerializeField] private VoidEventChannelSO _onStartButtonMainMenuEventSO;
    [SerializeField] private VoidEventChannelSO _onSleepEndEventSO;
    private void Awake()
    {
        _anim = GetComponent<Animator>();
    }
    private void OnEnable()
    {
        _onStartButtonMainMenuEventSO.EventChannel += Sleep;
    }
    private void OnDisable() {
        _onStartButtonMainMenuEventSO.EventChannel -= Sleep;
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
}
