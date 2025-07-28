using UnityEngine;

public class Health : MonoBehaviour
{
    public float _curHP {get; private set; }
    [SerializeField] private float _maxHP = 100f;
    private void Awake()
    {
        InitHP();
    }
    private void InitHP()
    {
        _curHP = _maxHP;
    }
}
