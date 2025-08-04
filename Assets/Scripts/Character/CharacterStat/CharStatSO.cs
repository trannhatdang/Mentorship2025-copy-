using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
[CreateAssetMenu(fileName = "CharStatSO", menuName = "Stat/CharStatSO")]
public class CharStatSO : ScriptableObject
{
    private Dictionary<CharStat, float> _stats = new Dictionary<CharStat, float>();

    /*
    @param charStat: CharStat want to be changed.
    @param StatProcessor: StatProcessor to handle the stat change, avoids race condition.
    */
    private Dictionary<CharStat, StatProcessor> _statChanges = new Dictionary<CharStat, StatProcessor>();

    public float ATK, DEF, DODGE, CRIT;

    private void OnEnable()
    {
        InitStat();
    }

    public void SetStat(CharStat stat, float value)
    {
        if (_statChanges.TryGetValue(stat, out var processor))
        {
            processor.ValueQueue.Enqueue(value);

            if(!processor.setLock)
            // if (processor.Lock.WaitAsync(0).IsCompletedSuccessfully)
            {
                _ = HandleSetStatRequest(stat, processor);
            }
        }

        else
        {
            Debug.LogWarning("Stat not found: " + stat);
        }
    }
    private async UniTask HandleSetStatRequest(CharStat stat, StatProcessor processor)
    {
        try
        {
            processor.setLock = true;
            await UniTask.WaitForEndOfFrame();

            while (processor.ValueQueue.TryDequeue(out float value))
            {
                if (_stats.ContainsKey(stat))
                {
                    _stats[stat] += value;
                }
                else
                {
                    Debug.LogWarning($"Trying to process stat '{stat}' but it was not initialized in the dictionary.");
                }
            }
        }
        catch (OperationCanceledException)
        {
            Debug.LogWarning($"Operation for setting stat {stat} was cancelled.");
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"An error occurred while processing stat {stat}: {ex}");
        }
        finally
        {
            // processor.Lock.Release();
            processor.setLock = false;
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

    private void InitStat()
    {
        foreach (var stat in CharStatUtils.GetStatList())
        {
            _stats[stat] = 0f;
            _statChanges[stat] = new StatProcessor();
        }
    }
}