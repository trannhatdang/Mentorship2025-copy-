using CustomObjectPool;
using UnityEngine;

public class TestOPM : MonoBehaviour
{
    [SerializeField] private GameObject _prefab;
    [SerializeField] private Transform _trans;
    private ObjectPooler<HitObject> _pool;
    private int _initNum = 5;
    private void Awake()
    {
        _pool = new ObjectPooler<HitObject>(_prefab, _trans, _initNum);
        // ObjectPoolManager.RegisterPool(this, _pool);
    }
    private void OnDestroy()
    {
        // ObjectPoolManager.UnRegisterPool(this, _pool);
    }
    private void OnEnable()
    {
        ObjectPoolManager.RegisterPool(this, _pool);
    }
    private void OnDisable()
    {
        ObjectPoolManager.UnRegisterPool(this, _pool);
    }
    public void GetHitEffect()
    {

        ObjectPoolManager.GetPoolingObject<TestOPM>()?.Test();
    }
    private void Test()
    {
        HitObject hitObj = _pool.GetElem();
        Vector3 pos = new Vector3(Random.Range(-3, 4), Random.Range(-3, 4));
        hitObj.transform.position = pos;
        hitObj.gameObject.SetActive(true);
        _pool.ReturnPool(hitObj);
    }

}
