using System;
using System.Collections.Generic;
using CustomObjectPool;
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
    public CharacterBase _playable;

    private void OnEnable()
    {
        InitStat();
    }

    public void SetStat(CharStat stat, float value, bool init = false)
    {
        if (_statChanges.TryGetValue(stat, out var processor))
        {
            processor.ValueQueue.Enqueue(value);

            if (!processor.setLock)
            // if (processor.Lock.WaitAsync(0).IsCompletedSuccessfully)
            {
                _ = HandleSetStatRequest(stat, processor, init);
            }
        }
        else
        {
            Debug.LogWarning("Stat not found: " + stat);
        }
    }
    /*
    @param stat: character stat.
    @param processor: a lock to avoid race condition.
    @param init: if true, stat = value, else stat += value.
    */
    private async UniTask HandleSetStatRequest(CharStat stat, StatProcessor processor, bool init = false)
    {
        try
        {
            processor.setLock = true;
            await UniTask.WaitForEndOfFrame();

            while (processor.ValueQueue.TryDequeue(out float value))
            {
                if (_stats.ContainsKey(stat))
                {
                    // Check init = true -> set stat = value.
                    if (init)
                    {
                        _stats[stat] = value;
                    }
                    // Check init = false -> add stat += value.
                    else
                    {
                        _stats[stat] += value;
                        // if(!init && _playable != null && value > 0)
                        // if (_playable != null && value > 0)
                        {
                            GetVFXEffect(stat);
                        }
                    }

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
    private void GetVFXEffect(CharStat stat)
    {
        switch (stat)
        {
            case CharStat.ATK:
                ObjectPoolManager.GetPoolingObject<AtkBuffVfxManager>()?
                .GetStatusEffect(_playable);
                break;
            case CharStat.DEF:
                ObjectPoolManager.GetPoolingObject<DefBuffVfxManager>()?
                .GetStatusEffect(_playable);
                break;
            case CharStat.Crit:
                ObjectPoolManager.GetPoolingObject<CritBuffVfxManager>()?
                .GetStatusEffect(_playable);
                break;
            case CharStat.Dodge:
                ObjectPoolManager.GetPoolingObject<DodgeBuffVfxManager>()?
                .GetStatusEffect(_playable);
                break;
            default:
                break;
        }
    }
    public void RegisterPlayable(CharacterBase character)
    {
        _playable = character;
    }
    public void UnregisterPlayable()
    {
        ObjectPoolManager.GetPoolingObject<AtkBuffVfxManager>()?
        .Remove(_playable);
        ObjectPoolManager.GetPoolingObject<DefBuffVfxManager>()?
        .Remove(_playable);
        ObjectPoolManager.GetPoolingObject<CritBuffVfxManager>()?
        .Remove(_playable);
        ObjectPoolManager.GetPoolingObject<DodgeBuffVfxManager>()?
        .Remove(_playable);
        _playable = null;
    }
}