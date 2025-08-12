using CustomObjectPool;
using UnityEngine;

public class HitEffectManager : MonoBehaviour
{
    private ObjectPooler<HitObject> _pool;
    [SerializeField] private int _initNum;
    [SerializeField] private GameObject _hitObjPrefab;
    private float _defaultScale;
    public static HitEffectManager Instance;
    private void Awake()
    {
        Instance = this;
        _defaultScale = _hitObjPrefab.transform.localScale.x;
        _pool = new ObjectPooler<HitObject>(_hitObjPrefab, transform, _initNum);
    }
    private void OnEnable() {
        ObjectPoolManager.RegisterPool(this, _pool);
    }
    private void OnDisable() {
        ObjectPoolManager.UnRegisterPool(this, _pool);
    }
    public HitObject GetHitEffect(Vector3 pos, bool isPlayer = false)
    {
        HitObject hitObj = _pool.GetElem();

        if (isPlayer) hitObj.transform.localScale = new Vector3(-1, 1, 1) * _defaultScale;
        else hitObj.transform.localScale = Vector3.one * _defaultScale;

        hitObj.transform.position = pos;
        hitObj.gameObject.SetActive(true);
        _pool.ReturnPool(hitObj);
        return hitObj;
    }
}
