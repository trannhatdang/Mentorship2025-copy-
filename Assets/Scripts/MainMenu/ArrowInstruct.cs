using DG.Tweening;
using UnityEngine;

public class ArrowInstruct : MonoBehaviour
{
    private Sequence _seq;
    private Vector3 _dir = new Vector3(1f, 1f, 0);
    [SerializeField] private float _dis = 1f;
    [SerializeField] private float _duration = 1f;
    private void OnEnable() {
        _seq = DOTween.Sequence();
        GetAnimInstruction();
    }
    private void OnDisable()
    {
        DOTween.Kill(_seq);
    }
    public void GetAnimInstruction()
    {
        _seq.Append(transform.DOMove(transform.position + _dir * _dis, _duration).SetEase(Ease.InOutQuad))
        .SetLoops(-1, LoopType.Yoyo);
    }
}
