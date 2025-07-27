using UnityEngine;

public abstract class CharacterBase : MonoBehaviour, IPlayable
{
    [SerializeField] protected PlayableListInforSO playableListInforSO;
    [SerializeField] protected VoidEventChannelSO turnEndEventSO;
    protected virtual void Awake()
    {
        playableListInforSO.RegisterPlayable(this);
    }
    protected virtual void OnDestroy()
    {
        playableListInforSO.UnregisterPlayable(this);
    }
    public abstract void BeginTurn();

    public abstract void EndTurn();

    
}
