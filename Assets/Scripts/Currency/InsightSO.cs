using UnityEngine;


[CreateAssetMenu(fileName = "InsightSO", menuName = "InsightSO")]
public class InsightSO : ScriptableObject {
    public int currentInsight = 0;
    public int maxInsight = 999999;
}
