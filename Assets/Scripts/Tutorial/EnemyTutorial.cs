using UnityEngine;

public class EnemyTutorial : EnemyBase
{
    private bool _isFirstTurn = true;
    private int stunRoundCount = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
    protected override void OnEnable()
    {
        base.OnEnable();
        hpInforSO.OnEndChangeHPEvent += Logger;
        _specialEffectEventChannel.OnSpecialEffectApplied += HandleSpecialEffect;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        hpInforSO.OnEndChangeHPEvent -= Logger;
        _specialEffectEventChannel.OnSpecialEffectApplied -= HandleSpecialEffect;
    }

    private void HandleSpecialEffect(SpecialEffect specialEffect)
    {
        if (specialEffect == null) return;
        if (specialEffect.effectType == SpecialEffectType.Stun)
        {
            stunRoundCount = specialEffect.remainingRounds;
            Debug.Log($"EnemyTutorial: Stunned for {stunRoundCount} rounds.");
        }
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
    void Update()
    {

    }

    public override void TurnBeginSkill()
    {
        if (stunRoundCount >= 0)
        {
            // If the enemy is stunned, skip their turn.
            Debug.Log("EnemyTutorial: Skipping turn due to stun.");
            stunRoundCount--;
            return;
        }
        if (_isFirstTurn)
        {
            // Change the enemy's emotion to neutral for the first turn.
            emotionHandler.ChangeEmotion(EmotionState.Neutral);
            _isFirstTurn = false;
        }
        // For all other next turns, keep the emotion as anger.
        else
        {
            // Change the enemy's emotion to angry for subsequent turns.
            emotionHandler.ChangeEmotion(EmotionState.Anger);
        }
    }

    public override void GetHit(float inDamage, EmotionState emotionState)
    {
        base.GetHit(inDamage, emotionState);
        Debug.Log("Damage Taken: " + inDamage + ". Current HP: " + hpInforSO.currentHP);
        hpInforSO.OnEndChangeHPEvent?.Invoke();
    }

    public override void Attack()
    {
        if (stunRoundCount >= 0)
        {
            Debug.Log("EnemyTutorial: Skipping attack due to stun.");
            return;
        }
        base.Attack();
    }
}
