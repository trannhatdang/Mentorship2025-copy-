using CustomObjectPool;
using UnityEngine;

public class DodgeBuffVfxManager : StatVFXEffectManager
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
