using System;
using UnityEngine;
[CreateAssetMenu(fileName = "FPInforSO", menuName = "FP/FPInforSO")]
public class FPInforSO : ScriptableObject
{
    public float maxFP = 100f;
    public float currentFP;

    // Event to notify when HP begins to change, usually used to update hp data.
    public Action<float> OnChangeFPEvent;

    // Event to notify when HP change ends, usually used to update hp UI.
    public Action OnEndChangeFPEvent;

}