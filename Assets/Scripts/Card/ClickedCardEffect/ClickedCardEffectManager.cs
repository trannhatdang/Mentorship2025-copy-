using System;
using CustomObjectPool;
using UnityEngine;

public class ClickedCardEffectManager : MonoBehaviour
{
    [SerializeField] private PlayableListInforSO _playableListInforSO;
    [SerializeField] private GameObject _clickedCardEffectPrefab;
    [SerializeField] private GameObject _trailEffectPrefab;
    [SerializeField] private Transform _container;
    private int _initNum = 4;
    private ObjectPooler<ClickCardEffect> _clickPool;
    private ObjectPooler<ClickedTrailEffect> _trailPool;
    private void Awake()
    {
        _clickPool = new ObjectPooler<ClickCardEffect>(_clickedCardEffectPrefab, _container, _initNum);
        _trailPool = new ObjectPooler<ClickedTrailEffect>(_trailEffectPrefab, transform, _initNum);

        ObjectPoolManager.RegisterPool(this, _clickPool);
    }
    private void OnDestroy()
    {
        ObjectPoolManager.UnRegisterPool(this, _clickPool);
    }


    public void GetClickEffect(RectTransform startRect, Action callback = null)
    {
        ClickCardEffect effect = _clickPool.GetElem();
        // effect.gameObject.SetActive(true);
        effect.GetEffect(startRect, () =>
        {
            _clickPool.ReturnPool(effect);
            effect.gameObject.SetActive(false);
            ClickedTrailEffect trail = _trailPool.GetElem();
            Vector3 startPos = Camera.main.ScreenToWorldPoint(startRect.position);
            Vector3 offset = new Vector3(0, 1, 0);
            trail.GetEffect(startPos, _playableListInforSO.player.transform.position + offset, 0.25f, callback);
        });
    }

}
