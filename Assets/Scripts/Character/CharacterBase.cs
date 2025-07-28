using System;
using UnityEngine;

public abstract class CharacterBase : MonoBehaviour, IPlayable
{
    public Action<float, EmotionState> OnHitEvent;
    public Action<float, EmotionState> OnAttackEvent;
    [SerializeField] protected PlayableListInforSO playableListInforSO;
    [SerializeField] protected VoidEventChannelSO turnEndEventSO;
    [SerializeField] protected EmotionHandler emotionHandler;
    protected virtual void Awake()
    {
        // playableListInforSO.RegisterPlayable(this);
    }
    protected virtual void OnDestroy()
    {
        // playableListInforSO.UnregisterPlayable(this);
    }
    public abstract void BeginTurn();

    public abstract void EndTurn();

    public abstract void Attack();

    public abstract void GetHit(float inDamage, EmotionState emotionState);
}
