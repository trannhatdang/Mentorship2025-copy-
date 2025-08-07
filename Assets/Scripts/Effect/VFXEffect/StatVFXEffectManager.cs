using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using CustomObjectPool;
using Cysharp.Threading.Tasks;
using TreeEditor;
using UnityEngine;


public class StatVFXEffectManager : MonoBehaviour
{
    public class VfxProcessor
    {
        public readonly ConcurrentQueue<ParticleSystem> ValueQueue = new ConcurrentQueue<ParticleSystem>();
        public bool setLock = false;
    }
    // Used to handle synchronous vfx effect.
    protected Dictionary<CharacterBase, VfxProcessor> vfxProc = new Dictionary<CharacterBase, VfxProcessor>();
    // protected ObjectPooler<ParticleSystem> pool;
    // [SerializeField] protected GameObject prefab;
    // [SerializeField] protected ParticleSystem PS;
    protected int initNum = 20;
    private Vector3 _offset = new Vector3(0f, 1f, 0f);

    private ObjectPooler<ParticleSystem> _atkPool, _defPool, _critPool, _dodgePool;
    [SerializeField] private GameObject _atkPrefab, _defPrefab, _critPrefab, _dodgePrefab;

    public static StatVFXEffectManager Instance;

    protected virtual void Awake()
    {
        Instance = this;
        // pool = new ObjectPooler<ParticleSystem>(prefab, transform, initNum);

        _atkPool = new ObjectPooler<ParticleSystem>(_atkPrefab, transform, initNum);
        _defPool = new ObjectPooler<ParticleSystem>(_defPrefab, transform, initNum);
        _critPool = new ObjectPooler<ParticleSystem>(_critPrefab, transform, initNum);
        _dodgePool = new ObjectPooler<ParticleSystem>(_dodgePrefab, transform, initNum);
    }


    // public async virtual void GetStatusEffect(CharacterBase character)
    // {

    //     if (!vfxProc.TryGetValue(character, out var processor))
    //     {
    //         processor = new VfxProcessor();
    //         vfxProc[character] = processor;
    //     }

    //     processor.ValueQueue.Enqueue(pool.GetElem());
    //     if (!processor.setLock)
    //     {

    //         await UniTask.WaitForEndOfFrame();
    //         _ = HandleGetStatRequest(character, processor);
    //     }

    // }
    private async UniTask HandleGetStatRequest(CharacterBase character, VfxProcessor processor)
    {
        try
        {

            while (processor.ValueQueue.TryDequeue(out var effect))
            {
                Debug.LogWarning(effect.name);
                effect.transform.position = character.transform.position + _offset;
                effect.transform.rotation = Quaternion.Euler(-90, 0f, 0f);
                effect.transform.SetParent(character.transform);
                effect.gameObject.SetActive(true);
                effect.Play();
                await UniTask.WaitForEndOfFrame(cancellationToken: this.GetCancellationTokenOnDestroy());
                // await UniTask.WaitUntil(() => !effect.isPlaying, cancellationToken: this.GetCancellationTokenOnDestroy());

                await UniTask.Delay(1000, cancellationToken: this.GetCancellationTokenOnDestroy());

                // pool.ReturnPool(effect);
            }
        }
        catch (OperationCanceledException)
        {

        }
        catch (Exception ex)
        {
            Debug.LogWarning(ex);
        }
        finally
        {
            processor.setLock = false;
        }
    }

    public virtual void GetStatusEffect(CharacterBase character, CharStat stat)
    {

        if (!vfxProc.TryGetValue(character, out var processor))
        {
            processor = new VfxProcessor();
            vfxProc[character] = processor;
        }

        // processor.ValueQueue.Enqueue(pool.GetElem());
        ParticleSystem effect;
        switch (stat)
        {
            case CharStat.ATK:
                effect = _atkPool.GetElem();
                processor.ValueQueue.Enqueue(effect);
                _atkPool.ReturnPool(effect);
                break;
            case CharStat.DEF:
                effect = _defPool.GetElem();
                processor.ValueQueue.Enqueue(effect);
                _defPool.ReturnPool(effect);
                break;
            case CharStat.Crit:
                effect = _critPool.GetElem();
                processor.ValueQueue.Enqueue(effect);
                _critPool.ReturnPool(effect);
                break;
            case CharStat.Dodge:
                effect = _dodgePool.GetElem();
                processor.ValueQueue.Enqueue(effect);
                _dodgePool.ReturnPool(effect);
                break;
            default:
                break;
        }

        if (!processor.setLock)
        {
            processor.setLock = true;
            // await UniTask.WaitForEndOfFrame();
            _ = HandleGetStatRequest(character, processor);
        }

    }


    public virtual bool Remove(CharacterBase character)
    {
        return vfxProc.Remove(character);
    }
}
