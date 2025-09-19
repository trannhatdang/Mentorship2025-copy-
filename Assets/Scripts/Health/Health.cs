using System;
using System.Collections.Concurrent;
using System.Threading;
using CustomObjectPool;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class Health : MonoBehaviour
{
    private CharacterBase _character;
    private readonly ConcurrentQueue<float> _valueQueue = new ConcurrentQueue<float>();

    // A lock to avoid race condition.
    private bool _setLock = false;

    [SerializeField] private HPInforSO _hpInforSO;
    private void Awake()
    {
        InitHP();
        _character = GetComponent<CharacterBase>();
        if (_character == null)
        {
            Debug.LogError("char is null in class Health.");
        }
    }
    private void OnEnable()
    {
        _hpInforSO.OnChangeHPEvent += ChangeHP;
    }
    private void OnDisable()
    {
        _hpInforSO.OnChangeHPEvent -= ChangeHP;
    }
    private void InitHP()
    {
        _hpInforSO.currentHP = _hpInforSO.maxHP;
    }


    private void ChangeHP(float amount)
    {
        _valueQueue.Enqueue(amount);
        if (!_setLock)
        {
            _ = HandleChangeHPRequest();
        }
        // if (amount > 0)
        // {
        //     Vector3 offset = new Vector3(0, 1f, 0);
        //     // CombatTextManager.Instance?
        //     ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
        //     .GetCombatTextEffect(amount.ToString(), transform.position + offset * 3);
        // }
    }
    private async UniTask HandleChangeHPRequest()
    {
        try
        {

            Vector3 offset = _character is Player ? new Vector3(0.5f, 1f, 0) : new Vector3(-1, 1, 0);

            _setLock = true;
            while (_valueQueue.TryDequeue(out float value))
            {
                // This is the "critical section" wanted to protect.
                _hpInforSO.currentHP = (float)Math.Round(Mathf.Clamp(_hpInforSO.currentHP + value, 0, _hpInforSO.maxHP), 1);

                if (value < 0)
                {
                    // Get combat text effect.
                    ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
                    .GetCombatTextEffect(value.ToString("F1"), transform.position + offset * 3, isCrit: _hpInforSO.isCrit);
                }
                else
                {// Get combat text effect.
                    ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
                    .GetCombatTextEffect(value.ToString("F1"), transform.position + offset * 3, isCrit: false);

                }

                if (_hpInforSO.currentHP <= 0)
                {
                    // Handle death logic here if needed.
                    _hpInforSO.OnDeathEvent?.Invoke();
                }

                // Wait for the end of the frame before the next value.
                await UniTask.WaitForEndOfFrame();

            }

        }
        catch (OperationCanceledException)
        {
            Debug.LogWarning("Operation for changing HP was cancelled.");
        }
        finally
        {
            _setLock = false;
            _hpInforSO.OnEndChangeHPEvent?.Invoke();
        }
    }

}
