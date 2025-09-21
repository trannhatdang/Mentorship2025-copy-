using UnityEngine;

public class EnemyTutorial : EnemyBase
{
    private bool _isFirstTurn = true;
    private int _dieTrigger = Animator.StringToHash("Die");
    protected override void OnEnable()
    {
        base.OnEnable();
        hpInforSO.OnEndChangeHPEvent += Logger;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        hpInforSO.OnEndChangeHPEvent -= Logger;
    }

    private void Logger()
    {
        Debug.Log($"Enemy HP: {hpInforSO.currentHP}/{hpInforSO.maxHP}");
    }
    protected override void Awake()
    {
        base.Awake();
    }
    // Update is called once per frame

    protected override void TurnBeginSkill()
    {
        if (cardEffectController.CheckStun())
        {
            Debug.Log("EnemyTutorial: Stunned, skipping turn.");
            return;
        }
        emotionHandler.ChangeEmotion(EmotionState.Anger);
        // HandleAtkRequest();
        Attack();
    }

    public override void GetHit(float inDamage, EmotionState emotionState)
    {
        base.GetHit(inDamage, emotionState);
        Debug.LogWarning("Damage Taken: " + inDamage + ". Current HP: " + hpInforSO.currentHP);
        hpInforSO.OnEndChangeHPEvent?.Invoke();
        if (hpInforSO.currentHP <= 0)
        {
            animator.SetTrigger(_dieTrigger);
        }
    }

    public override void HandleAtkRequest()
    {
        if (cardEffectController.CheckStun())
        {
            Debug.LogWarning("EnemyTutorial: Stunned, cannot attack.");
            return;
        }
        base.HandleAtkRequest();
    }
}
