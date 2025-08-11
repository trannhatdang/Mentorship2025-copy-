using UnityEngine;
using UnityEngine.UI;

public class ButtonInsElem : InsElem
{
    private Button _button;
    [SerializeField] private VoidEventChannelSO _getInstructionEventSO;
    [SerializeField] private VoidEventChannelSO _endInstructionEventSO;
    private void Awake()
    {
        _button = GetComponent<Button>();
        if(GameConfig.IsFirstGame) _button.onClick.AddListener(GetNextInstruction);
    }
    // private void OnDestroy()
    // {
    //     _button.onClick.RemoveListener(GetNextInstruction);
    // }
    public override void ActiveIns()
    {
        base.ActiveIns();
        activeInsEventSO.RaiseEvent(false);
    }
    private void GetNextInstruction()
    {
        _endInstructionEventSO.RaiseEvent();
        _getInstructionEventSO.RaiseEvent();
        _button.onClick.RemoveListener(GetNextInstruction);

    }
}
