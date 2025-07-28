using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private float _curHP;
    [SerializeField] private HPInforSO _hpInforSO;
    private void Awake()
    {
        InitHP();
    }
    private void InitHP()
    {
        _curHP = _hpInforSO.maxHP;
    }
    public void TakeDamage(float damage)
    {
        _curHP -= damage;

        if (_curHP <= 0)
        {
            // Handle character death
            _curHP = 0;
        }

    }
    
    public void Heal(float amount)
    {
        _curHP += amount;
        if (_curHP > _hpInforSO.maxHP)
        {
            _curHP = _hpInforSO.maxHP;
        }
    }
}
