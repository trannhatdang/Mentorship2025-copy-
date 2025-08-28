using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class DoFController : MonoBehaviour
{
    [SerializeField] private Volume _volume;
    [SerializeField]  private DepthOfField _depthOfField;
    private void Awake()
    {
        if (!_volume.profile.TryGet(out _depthOfField))
        {
            Debug.LogError("Depth of Field not found in the volume profile.");
            return;
        }
        _depthOfField.focalLength.value = 1f;
    }
    public void GetDoFEffect()
    {
        Sequence seq = DOTween.Sequence();
        _depthOfField.focalLength.value = 300f;
        seq.Append(DOTween.To(() => _depthOfField.focalLength.value, x => _depthOfField.focalLength.value = x, 1f, 10f));
        // .Append(DOTween.To(() => _depthOfField.focalLength.value, x => _depthOfField.focalLength.value = x, 100f, 2f))
        // .Append(DOTween.To(() => _depthOfField.focalLength.value, x => _depthOfField.focalLength.value = x, 1f, 2f));
        Debug.Log("DoF Effect Triggered");
    }
}
