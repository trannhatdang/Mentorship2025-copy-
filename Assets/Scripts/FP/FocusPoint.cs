using UnityEngine;

public class FocusPoint : MonoBehaviour
{
    [SerializeField] private FPInforSO _fpInforSO;
    private void OnEnable() {
        _fpInforSO.OnChangeFPEvent += ChangeFP;
    }
    private void OnDisable() {
        _fpInforSO.OnChangeFPEvent -= ChangeFP;
    }
    private void Start() {
        Init();
    }
    private void Init()
    {
        _fpInforSO.currentFP = _fpInforSO.maxFP;
    }

    private void ChangeFP(float amount)
    {
        _fpInforSO.currentFP = Mathf.Clamp(_fpInforSO.currentFP + amount, 0, _fpInforSO.maxFP);
        _fpInforSO.OnEndChangeFPEvent?.Invoke();
    }
}
