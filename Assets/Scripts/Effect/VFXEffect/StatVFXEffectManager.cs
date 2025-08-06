using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using CustomObjectPool;
using Cysharp.Threading.Tasks;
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
    protected ObjectPooler<ParticleSystem> pool;
    [SerializeField] protected GameObject prefab;
    // [SerializeField] protected ParticleSystem PS;
    protected int initNum = 3;
    private Vector3 _offset = new Vector3(0f, 1f, 0f);
    protected virtual void Awake()
    {
        pool = new ObjectPooler<ParticleSystem>(prefab, transform, initNum);

    }


    public virtual void GetStatusEffect(CharacterBase character)
    {

        if (!vfxProc.TryGetValue(character, out var processor))
        {
            processor = new VfxProcessor();
            vfxProc[character] = processor;
        }
        
        processor.ValueQueue.Enqueue(pool.GetElem());
        if (!processor.setLock)
        {
            _ = HandleGetStatRequest(character, processor);
        }

    }
    private async UniTask HandleGetStatRequest(CharacterBase character, VfxProcessor processor)
    {
        try
        {
            processor.setLock = true;
            while (processor.ValueQueue.TryDequeue(out var effect))
            {
                effect.transform.position = character.transform.position + _offset;
                effect.transform.rotation = Quaternion.Euler(-90, 0f, 0f);
                effect.transform.SetParent(character.transform);
                effect.gameObject.SetActive(true);
                effect.Play();
                // await UniTask.WaitForEndOfFrame(cancellationToken: this.GetCancellationTokenOnDestroy());
                await UniTask.WaitUntil(() => !effect.isPlaying, cancellationToken: this.GetCancellationTokenOnDestroy());
                pool.ReturnPool(effect);
                // await UniTask.Delay(1000, cancellationToken: this.GetCancellationTokenOnDestroy());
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
    public virtual bool Remove(CharacterBase character)
    {
        return vfxProc.Remove(character);
    }
}
