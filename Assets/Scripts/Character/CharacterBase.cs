using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Unity.Android.Gradle.Manifest;
using UnityEngine;

public abstract class CharacterBase : MonoBehaviour, IPlayable
{
    public Func<float, EmotionState, float> OnHitEvent;
    public Action<float, EmotionState> OnAttackEvent;
    public CharStatSO charStatSO;
    [SerializeField] protected PlayableListInforSO playableListInforSO;
    [SerializeField] protected VoidEventChannelSO turnEndEventSO;
    [SerializeField] protected BoolEventChannelSO gameEndEventSO;
    [SerializeField] protected PassiveEventChannelSO _passiveEventChannel;
    [SerializeField] protected EmotionHandler emotionHandler;

    public HPInforSO hpInforSO;

    protected Animator animator;

    protected SpriteRenderer sprtRenderer;

    public CardEffectController cardEffectController;

    public bool canATK { get; set; } = true;
    protected virtual void Awake()
    {
        animator = GetComponent<Animator>();
        sprtRenderer = GetComponent<SpriteRenderer>();
    }
    protected virtual void OnEnable()
    {
        charStatSO.RegisterPlayable(this);
        playableListInforSO.RegisterPlayable(this);
        hpInforSO.OnDeathEvent += Death;
    }
    protected virtual void OnDisable()
    {
        charStatSO.UnregisterPlayable();
        playableListInforSO.UnregisterPlayable(this);
        hpInforSO.OnDeathEvent -= Death;
    }
    public EmotionHandler GetEmotionHandler()
    {
        return emotionHandler;
    }
    public abstract void BeginTurn();

    public abstract void EndTurn();
    public virtual void Death()
    {
        // await UniTask.CompletedTask;
    }

    // Used to raise attack in order.
    public void Attack()
    {
        AtkOrderEventChannel.RaiseEvent(this);
    }
    
    // Main function to handle attack.
    public virtual void HandleAtkRequest() { }

    public abstract void GetHit(float inDamage, EmotionState emotionState);

    // Used in anim clip event.
    public void BeginHitEffect()
    {
        sprtRenderer.color = Color.red;
        CamShakeEvent.RaiseEvent(0.5f, 0.5f);

    }
    public void EndHitEffect()
    {
        sprtRenderer.color = Color.white;
    }
    protected virtual void GetDodgeAnim(float offset, float duration)
    {
        transform.DOMoveX(transform.position.x + offset, duration)
        .SetEase(Ease.InOutQuad)
        .OnComplete(() =>
        {
            transform.DOMoveX(transform.position.x - offset, duration)
            .SetEase(Ease.InOutQuad);
        });
    }
    
}
