using UnityEngine;


[CreateAssetMenu(fileName = "StageSlotInfoSO", menuName = "StageSlotInfoSO")]
public class StageSlotInfoSO : ScriptableObject
{
    public bool isLock = true;
    public float scaleDam = 1f;
    public int winReceivePoint = 100;
    public int loseReceivePoint = 10;
    public StageSlotInfoSO nextStageSlotInfoSO;
    public HPInforSO hpInforSO;
    public int newStageLv = 0;
    public string nameEnemy;
    public void ScaleUp()
    {
        scaleDam += 0.5f;
        winReceivePoint += 50;
        loseReceivePoint += 5;
        hpInforSO.maxHP *= 1.2f;
        newStageLv++;
    }

    public void UnlockNextStage()
    {
        if (nextStageSlotInfoSO == null) return;

        nextStageSlotInfoSO.isLock = false;
    }
    
}