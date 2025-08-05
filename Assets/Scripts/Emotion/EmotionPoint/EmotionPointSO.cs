using UnityEngine;
using UnityEngine.UIElements;
[CreateAssetMenu(fileName = "EmotionPointSO", menuName = "EmotionPointSO")]
public class EmotionPointSO : ScriptableObject
{
    public int JoyPoint = 1;
    public int AngerPoint = 1;
    public int SorrowPoint = 1;
    public int FearPoint = 1;
    public HPInforSO playerHPInforSO;
    public FPInforSO playerFPInforSO;

    public float BaseATK = 10f;
    public float BaseDEF = 25f;
    public float BaseDodge = 20f;
    public float BaseCrit = 20f;

    public void UpgradeEmotionPoint(EmotionState emotion)
    {
        switch (emotion)
        {
            case EmotionState.Joy:
                playerHPInforSO.maxHP += JoyPoint - 1;
                playerFPInforSO.maxFP += JoyPoint / 2;
                break;
            case EmotionState.Sorrow:
                BaseDEF += SorrowPoint - 1;
                break;
            case EmotionState.Anger:
                BaseATK += AngerPoint - 1;
                break;
            case EmotionState.Fear:
                BaseDodge += FearPoint - 1;
                break;
            default:
                break;
        }
    }
    
}
