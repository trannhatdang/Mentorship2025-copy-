using System;
using CustomObjectPool;
using DG.Tweening;
using UnityEngine;

public class ClickedCardEffectManager : MonoBehaviour
{
    [SerializeField] private PlayableListInforSO _playableListInforSO;
    [SerializeField] private GameObject _clickedCardEffectPrefab;
    // [SerializeField] private GameObject _trailEffectPrefab;
    [SerializeField] private RectTransform _container;
    [SerializeField] private RectTransform _discardPile;
    private int _initNum = 4;
    private ObjectPooler<ClickCardEffect> _clickPool;
    // private ObjectPooler<ClickedTrailEffect> _trailPool;

    private float _duration = 0.5f;
    private void Awake()
    {
        _clickPool = new ObjectPooler<ClickCardEffect>(_clickedCardEffectPrefab, _container, _initNum);
        // _trailPool = new ObjectPooler<ClickedTrailEffect>(_trailEffectPrefab, transform, _initNum);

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
        (effect.transform as RectTransform).localScale = Vector3.one;
        effect.GetEffect(startRect, () =>
        {
            _clickPool.ReturnPool(effect);
            effect.transform.SetParent(_container);
            effect.gameObject.SetActive(false);
            // ClickedTrailEffect trail = _trailPool.GetElem();
            Vector3 startPos = Camera.main.ScreenToWorldPoint(startRect.position);
            Vector3 offset = new Vector3(0, 1, 0);
            // trail.GetEffect(startPos, _playableListInforSO.player.transform.position + offset, 0.25f, callback);

            // Move anim.
            startRect.DOAnchorPos(transform.parent.InverseTransformPoint(_container.position), _duration * 0.5f).SetEase(Ease.InOutQuad)
            .OnComplete(() =>
            {
                startRect.DOAnchorPos(transform.parent.InverseTransformPoint(_discardPile.position), _duration * 0.5f).SetEase(Ease.InOutQuad)
                .OnComplete(() => callback?.Invoke());

                // Rotate anim.
                startRect.DORotate(new Vector3(0f, 0f, 360f), 0.1f, RotateMode.FastBeyond360).SetEase(Ease.Linear)
                .SetLoops(-1, LoopType.Yoyo);

                // Scale anim.
                startRect.DOScale(0f, _duration * 0.5f)
                .OnComplete(() =>
                {
                    startRect.localScale = Vector3.one;
                    DOTween.Kill(startRect);
                });
            });



        });
    }

}
