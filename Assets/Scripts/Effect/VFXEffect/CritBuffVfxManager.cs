using CustomObjectPool;
using UnityEngine;

public class CritBuffVfxManager : StatVFXEffectManager
{
    protected virtual void OnEnable()
    {
        ObjectPoolManager.RegisterPool(this, pool);

    }
    protected virtual void OnDisable()
    {
        ObjectPoolManager.UnRegisterPool(this, pool);
    }
}
