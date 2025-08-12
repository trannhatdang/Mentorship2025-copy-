using UnityEngine;

public class StageSlotWithIns : StageSlot
{
    [SerializeField] protected VoidEventChannelSO getInstructionEventSO;
    [SerializeField] protected VoidEventChannelSO endInstructionEventSO;

    private void Start()
    {
        if (GameConfig.IsFirstWinEnemy && _stageSlotInfoSO.newStageLv == 1)
        {
            getInstructionEventSO.RaiseEvent();
            GameConfig.IsFirstWinEnemy = false;
           
        }
        else
        {
            // endInstructionEventSO.RaiseEvent();
        }
    }
}
