using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private HPInforSO _hpInforSO;
    private void Awake()
    {
        InitHP();
    }
    private void OnEnable() {
        _hpInforSO.OnChangeHPEvent += ChangeHP;
    }
    private void OnDisable() {
        _hpInforSO.OnChangeHPEvent -= ChangeHP;
    }
    private void InitHP()
    {
        _hpInforSO.currentHP = _hpInforSO.maxHP;
    }


    private void ChangeHP(float amount)
    {
        _hpInforSO.currentHP += amount;
        if (_hpInforSO.currentHP > _hpInforSO.maxHP)
        {
            _hpInforSO.currentHP = _hpInforSO.maxHP;
        }
        else if (_hpInforSO.currentHP < 0)
        {
            _hpInforSO.currentHP = 0;
            // Handle character death if needed
        }
    }
    
}
