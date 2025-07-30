using System;
using System.Collections.Concurrent;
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

    private void OnEnable()
    {
        InitStat();
    }

    public void SetStat(CharStat stat, float value)
    {
        if (_statChanges.TryGetValue(stat, out var processor))
        {
            processor.ValueQueue.Enqueue(value);

            if (processor.Lock.WaitAsync(0).IsCompletedSuccessfully)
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
            // The lock was already acquired in SetStat, now we process the queue.
            while (processor.ValueQueue.TryDequeue(out float value))
            {
                // This is the "critical section" you wanted to protect.
                _stats[stat] += value;

                // Wait for the end of the frame before processing the next item.
                await UniTask.WaitForEndOfFrame();
            }
        }
        catch (OperationCanceledException)
        {
            Debug.LogWarning($"Operation for setting stat {stat} was cancelled.");
        }
        finally
        {
            processor.Lock.Release();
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
        foreach(var stat in CharStatUtils.GetStatList())
        {
            _stats[stat] = 0f;
            _statChanges[stat] = new StatProcessor();
        }
    }
}