using CustomObjectPool;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NotiPopup : MonoBehaviour
{
    [SerializeField] private GameObject _notiPrefab;

    private ObjectPooler<NotiContainer> _notiPooler;
    private int _initNum = 5;
    private void Awake()
    {
        _notiPooler = new ObjectPooler<NotiContainer>(_notiPrefab, transform, _initNum);
    }
    private void OnEnable() {
        ObjectPoolManager.RegisterPool(this, _notiPooler);
    }
    private void OnDisable() {
        ObjectPoolManager.UnRegisterPool(this, _notiPooler);
    }
    public void DisplayNoti(string content)
    {
        NotiContainer noti = _notiPooler.GetElem();
        noti.Display(content);
        _notiPooler.ReturnPool(noti);

    }
}
