using UnityEngine;


[CreateAssetMenu(fileName = "StageSlotInfoSO", menuName = "StageSlotInfoSO")]
public class StageSlotInfoSO : ScriptableObject
{
    public bool isLock = true;
    public float scaleDam = 1f;
    public int winReceivePoint = 100;
    public int loseReceivePoint = 5;
    public StageSlotInfoSO nextStageSlotInfoSO;
    public HPInforSO hpInforSO;
    public int newStageLv = 0;
    public string nameEnemy;
    public void ScaleUp()
    {
        scaleDam += 0.3f;
        winReceivePoint += 50;
        loseReceivePoint += 1;
        hpInforSO.maxHP *= 1.3f;
        newStageLv++;

        hpInforSO.maxHP = (float)System.Math.Round(hpInforSO.maxHP, 0);
    }

    public void UnlockNextStage()
    {
        if (nextStageSlotInfoSO == null) return;

        nextStageSlotInfoSO.isLock = false;
    }
    
}