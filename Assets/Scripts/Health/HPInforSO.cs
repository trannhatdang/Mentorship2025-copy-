using System;
using UnityEngine;
[CreateAssetMenu(fileName = "HPInforSO", menuName = "Health/HPInforSO")]
public class HPInforSO : ScriptableObject
{
    public float maxHP = 100f;
    public float currentHP;

    // Event to notify when HP begins to change, usually used to update hp data.
    public Action<float> OnChangeHPEvent;

    // Event to notify when HP change ends, usually used to update hp UI.
    public Action OnEndChangeHPEvent;

    public Action OnDeathEvent;

    public bool isCrit{ get; set; } = false;

}