using System;
using TMPro;
using UnityEngine;

public abstract class CharacterBase : MonoBehaviour, IPlayable
{
    public Func<float, EmotionState, float> OnHitEvent;
    public Action<float, EmotionState> OnAttackEvent;
    public CharStatSO charStatSO;
    [SerializeField] protected PlayableListInforSO playableListInforSO;
    [SerializeField] protected VoidEventChannelSO turnEndEventSO;
    [SerializeField] protected EmotionHandler emotionHandler;

    [SerializeField] protected HPInforSO hpInforSO;

    [SerializeField] protected Animator animator;

    protected virtual void Awake()
    {
        // playableListInforSO.RegisterPlayable(this);
	//animator = GetComponent<Animator>();
    }
    protected virtual void OnDestroy()
    {
        // playableListInforSO.UnregisterPlayable(this);
    }
    public EmotionHandler GetEmotionHandler()
    {
        return emotionHandler;
    }
    public abstract void BeginTurn();

    public abstract void EndTurn();

    public abstract void Attack();

    public abstract void GetHit(float inDamage, EmotionState emotionState);
}
