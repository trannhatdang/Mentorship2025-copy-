using System;
using UnityEngine;



[CreateAssetMenu(fileName = "HPInforSO", menuName = "Health/HPInforSO")]
public class HPInforSO : ScriptableObject
{
    public float maxHP = 100f;
    public float currentHP;
    public Action<float> OnChangeHPEvent;

}