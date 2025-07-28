using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "CharStatSO", menuName = "Stat/CharStatSO")]
public class CharStatSO : ScriptableObject
{
    public float maxHP = 100f;

    private Dictionary<CharStat, float> _stats = new Dictionary<CharStat, float>();
    public void SetStat(CharStat stat, float value)
    {
        if (_stats.ContainsKey(stat))
        {
            _stats[stat] = value;
        }
        else
        {
            _stats.Add(stat, value);
        }
    }
    public float GetStat(CharStat stat)
    {
        if (_stats.TryGetValue(stat, out float value))
        {
            return value;
        }
        Debug.LogError("Stat not found: " + stat);
        return -1f;
    }
}