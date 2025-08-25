using UnityEngine;

public class EnemyTutorial : EnemyBase
{
    private bool _isFirstTurn = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }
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
    void Update()
    {

    }

    public override void TurnBeginSkill()
    {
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
}
