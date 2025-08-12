using CustomObjectPool;
using UnityEngine;

public class HitObject : MonoBehaviour
{
    private void OnEnable() {
        
    }
    private void OnDisable()
    {
              
    }
    public void OnEffectStart()
    {

    }
    public void OnEffectEnd()
    {
        gameObject.SetActive(false);
        // ObjectPoolManager.ReturnToPool<HitEffectManager, HitObject>(this); 
    }
}
