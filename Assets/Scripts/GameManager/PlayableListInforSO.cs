using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayableListInforSO", menuName = "PlayableListInforSO")]
public class PlayableListInforSO : ScriptableObject
{
    [SerializeField] private List<IPlayable> _playableList = new List<IPlayable>();
    private int _currentPlayableIndex = 0;

    [HideInInspector]
    public Player player;

    [HideInInspector]
    public EnemyBase enemy;

    #region (Un)Register
    public void RegisterPlayable(IPlayable playable)
    {
        if (!_playableList.Contains(playable))
        {
            _playableList.Add(playable);

            if (playable is Player) player = (Player)playable;
            else if (playable is EnemyBase) enemy = (EnemyBase)playable;
        }
        else
        {
            Debug.LogWarning("Playable already registered: " + playable);
        }

        if (_playableList.Count == GameConfig.PlayableMaxNumInComBat)
        {
            player.OnAttackEvent += enemy.GetHit;
            enemy.OnAttackEvent += player.GetHit;
        }

    }
    public void UnregisterPlayable(IPlayable playable)
    {
        if (_playableList.Contains(playable))
        {
            _playableList.Remove(playable);

            if (_playableList.Count == GameConfig.PlayableMaxNumInComBat)
            {
                player.OnAttackEvent -= enemy.GetHit;
                enemy.OnAttackEvent -= player.GetHit;
            }
        }
        else
        {
            Debug.LogWarning("Playable not found in list: " + playable);
        }
    }
    #endregion

    #region Getter
    public int GetPlayableIndex(IPlayable playable)
    {
        int index = _playableList.IndexOf(playable);
        if (index >= 0)
        {
            return index;
        }
        Debug.LogError("Playable not found in list: " + playable);
        return -1;
    }

    public IPlayable GetPlayable(int index)
    {
        if (index >= 0 && index < _playableList.Count)
        {
            return _playableList[index];
        }

        Debug.LogError("Index out of range: " + index);
        return null;
    }
    public int GetPlayableCount()
    {
        return _playableList.Count;
    }

    public IPlayable GetCurrentPlayable()
    {
        if (_playableList.Count == 0)
        {
            Debug.LogError("No playables registered.");
            return null;
        }
        return _playableList[_currentPlayableIndex];
    }

    public IPlayable GetNextPlayable()
    {
        if (_playableList.Count == 0)
        {
            Debug.LogError("No playables registered.");
            return null;
        }
        _currentPlayableIndex = (_currentPlayableIndex + 1) % _playableList.Count;
        return _playableList[_currentPlayableIndex];
    }

    public void SetCurrentPlayableIndex(IPlayable _firstPlayable)
    {
	_currentPlayableIndex = GetPlayableIndex(_firstPlayable);
    }

    #endregion

}
