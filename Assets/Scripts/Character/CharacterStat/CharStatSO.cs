using System;
using System.Collections.Generic;
using CustomObjectPool;
using Cysharp.Threading.Tasks;
using UnityEngine;
[CreateAssetMenu(fileName = "CharStatSO", menuName = "Stat/CharStatSO")]
public class CharStatSO : ScriptableObject
{
    // Track temporary stat boosts with their remaining rounds
    private Dictionary<CharStat, List<TempStatBoost>> _tempStatBoosts = new Dictionary<CharStat, List<TempStatBoost>>();
    [SerializeField] private VoidEventChannelSO _totalTurnStartEventSO;
    private Dictionary<CharStat, float> _stats = new Dictionary<CharStat, float>();

    // Used to display in editor.
    [SerializeField] private float _ATK;
    [SerializeField] private float _DEF;
    [SerializeField] private float _Crit;
    [SerializeField] private float _Dodge;


    /*
    @param charStat: CharStat want to be changed.
    @param StatProcessor: StatProcessor to handle the stat change, avoids race condition.
    */
    private Dictionary<CharStat, StatProcessor> _statChanges = new Dictionary<CharStat, StatProcessor>();
    private CharacterBase _playable;

    private void OnEnable()
    {
        InitStat();
        _totalTurnStartEventSO.EventChannel += OnTotalTurnStart;
    }
    private void OnDisable()
    {
        _totalTurnStartEventSO.EventChannel -= OnTotalTurnStart;
    }
    private void DisplayStatInEditor(CharStat stat)
    {
        switch (stat)
        {
            case CharStat.ATK:
                _ATK = _stats[stat];
                break;
            case CharStat.DEF:
                _DEF = _stats[stat];
                break;
            case CharStat.Crit:
                _Crit = _stats[stat];
                break;
            case CharStat.Dodge:
                _Dodge = _stats[stat];
                break;
            default:
                Debug.LogWarning("Stat not found: " + stat);
                break;
        }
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
            // await UniTask.WaitForEndOfFrame();

            while (processor.ValueQueue.TryDequeue(out float value))
            {
                if (_stats.ContainsKey(stat))
                {
                    // Check init = true -> set stat = value.
                    if (stat == CharStat.Dodge)
                    {
                        Debug.Log("abc");
                    }
                    if (init)
                    {
                        _stats[stat] = value;
                        DisplayStatInEditor(stat);
                    }
                    // Check init = false -> add stat += value.
                    else
                    {
                        _stats[stat] += value;
                        // if(!init && _playable != null && value > 0)
                        if (_playable != null && value > 0)
                        {
                            GetVFXEffect(stat);
                        }
                        DisplayStatInEditor(stat);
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
            await UniTask.CompletedTask;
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
            DisplayStatInEditor(stat);
        }
    }
    private void GetVFXEffect(CharStat stat)
    {
        // switch (stat)
        // {
        //     case CharStat.ATK:
        //         ObjectPoolManager.GetPoolingObject<AtkBuffVfxManager>()?
        //         .GetStatusEffect(_playable);
        //         break;
        //     case CharStat.DEF:
        //         ObjectPoolManager.GetPoolingObject<DefBuffVfxManager>()?
        //         .GetStatusEffect(_playable);
        //         break;
        //     case CharStat.Crit:
        //         ObjectPoolManager.GetPoolingObject<CritBuffVfxManager>()?
        //         .GetStatusEffect(_playable);
        //         break;
        //     case CharStat.Dodge:
        //         ObjectPoolManager.GetPoolingObject<DodgeBuffVfxManager>()?
        //         .GetStatusEffect(_playable);
        //         break;
        //     default:
        //         break;
        // }
        StatVFXEffectManager.Instance.GetStatusEffect(_playable, stat);
    }
    public void RegisterPlayable(CharacterBase character)
   
    {
        _playable = character;
    }

    /*
    This method is called at the start of each turn to reset all stats to their base values
    and to process any temporary stat boosts that have been applied.
    */
    private void OnTotalTurnStart()
    {
        foreach (var statType in _tempStatBoosts.Keys)
        {
            var boosts = _tempStatBoosts[statType];
            var boostsToRemove = new List<TempStatBoost>();

            foreach (var boost in boosts)
            {
                boost.remainingRounds--;

                if (boost.remainingRounds <= 0)
                {
                    boostsToRemove.Add(boost);
                    // Remove the boost by applying negative value
                    SetStat(statType, -boost.value, false);
                    Debug.Log($"Temporary {statType} boost expired: -{boost.value}");
                    Debug.Log($"Current {statType} after expiration: {_stats[statType]}, before: {_stats[statType] + boost.value}");
                }
            }

            // Remove expired boosts
            foreach (var expiredBoost in boostsToRemove)
            {
                boosts.Remove(expiredBoost);
            }
        }
    }
    // This function is used to Handle round-based stat tracking
    /* @param stat: CharStat to be boosted.
       @param value: The value to boost the stat by.
       @param numberOfRounds: The number of rounds the boost should last.
       @param init: If true, this is an initial setup, otherwise it's a temporary boost.
    */
    public void SetStatWithRounds(CharStat stat, float value, uint numberOfRounds, bool init = false)
    {
        if (numberOfRounds > 0)
        {
            // This is a temporary boost with rounds
            AddTempStatBoost(stat, value, numberOfRounds);
        }
        else
        {
            // This is a permanent change (if use activate it)
            // SetStat(stat, value, init);
            Debug.LogWarning("Setting stat with zero rounds is not allowed. Use SetStat for permanent changes.");
        }
    }
    private void AddTempStatBoost(CharStat stat, float value, uint numberOfRounds)
    {
        if (!_tempStatBoosts.ContainsKey(stat))
        {
            _tempStatBoosts[stat] = new List<TempStatBoost>();
        }

        // Add the temporary boost
        _tempStatBoosts[stat].Add(new TempStatBoost(value, numberOfRounds));
        Debug.Log($"Temporary {stat} boost applied: +{value} for {numberOfRounds} rounds. Before: {_stats[stat]}, After: {_stats[stat] + value}");
        SetStat(stat, value, false); // Apply the boost immediately
    }
    public void UnregisterPlayable()
    {
        // ObjectPoolManager.GetPoolingObject<AtkBuffVfxManager>()?
        // .Remove(_playable);
        // ObjectPoolManager.GetPoolingObject<DefBuffVfxManager>()?
        // .Remove(_playable);
        // ObjectPoolManager.GetPoolingObject<CritBuffVfxManager>()?
        // .Remove(_playable);
        // ObjectPoolManager.GetPoolingObject<DodgeBuffVfxManager>()?
        // .Remove(_playable);
        _playable = null;
    }
}
