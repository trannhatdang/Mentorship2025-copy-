using DG.Tweening;
using UnityEngine;

public class IntroImgEffect : MonoBehaviour
{
    [SerializeField] protected Material material;
    public float startOffsetX = 0, endOffsetX = 1;
    public float duration = 1f;

    private void Start() {
        material.mainTextureOffset = new Vector2(startOffsetX, 0);
    }
    private void OnEnable()
    {
        
        GetEffect();
    }
    private void OnDisable()
    {
        DOTween.Kill(this);
    }
    public virtual void GetEffect()
    {

        DOTween.To(() => material.mainTextureOffset.x, x => material.mainTextureOffset = new Vector2(x, 0), endOffsetX, duration);
    }
}
