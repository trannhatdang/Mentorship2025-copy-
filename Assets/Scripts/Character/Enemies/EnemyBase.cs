using CustomObjectPool;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class EnemyBase : CharacterBase
{
    [SerializeField] CharacteristicSO _characteristic;
    int _timeSinceLastEmotionChange = 0;
    int _currActiveEmotionCounter = 0;
    protected override void Awake()
    {
        base.Awake();
        charStatSO.SetStat(CharStat.ATK, 50);
        charStatSO.SetStat(CharStat.DEF, 30);
        charStatSO.SetStat(CharStat.Dodge, 15);
        charStatSO.SetStat(CharStat.Crit, 30);
    }
    private void OnEnable()
    {
        emotionHandler._emotionStateEventChannelSO.EventChannel += ResetEmotionChangeCounter;
    }
    private void OnDisable()
    {
        emotionHandler._emotionStateEventChannelSO.EventChannel -= ResetEmotionChangeCounter;
    }
    public override void Attack()
    {
        // Implement the logic for enemy attack.
	animator.SetTrigger("Attack");
        OnAttackEvent?.Invoke(charStatSO.GetStat(CharStat.ATK)
                        , emotionHandler.currentEmotion.GetCurrentEmotion());
    }

    public async override void BeginTurn()
    {   
        if (playableListInforSO.player.GetEmotionHandler().currentEmotion.GetCurrentEmotion() == EmotionState.Anger)
        {
            if (Utils.GetPercent(EmotionManager.FearFacedAngerPercent))
            {
                emotionHandler.Change2SorrowEmotion();
            }
        }
        // Implement the logic for beginning the enemy's turn.
        if (_timeSinceLastEmotionChange >= 3)
        {
            ActiveEmotionChange();
        }

        await UniTask.Delay(2000);
        Attack();
        await UniTask.Delay(1000);
        EndTurn();
    }

    public override void EndTurn()
    {
        // Handle end of turn logic for the enemy.

        _timeSinceLastEmotionChange++;
        turnEndEventSO.RaiseEvent();
    }

    public override void GetHit(float inDamage, EmotionState emotionState)
    {
        // Implement the logic for when the enemy gets hit.
        bool isOpposed = false;
        bool isCrit = false;

        EmotionManager.OnHitEvent(emotionHandler);

        float finalDamage = OnHitEvent?.Invoke(inDamage, emotionState) ?? inDamage;
        if (finalDamage != inDamage) isOpposed = true;
        
        // Check crit.
        if (Utils.GetPercent(charStatSO.GetStat(CharStat.Crit)))
        {
            // Increase damage by 25%.
            finalDamage += finalDamage * (GameConfig.CritIncDam / 100f);
            isCrit = true;
        }

        // Check dodge.
        if (Utils.GetPercent(charStatSO.GetStat(CharStat.Dodge)))
        {
            // Player dodged the attack.
            EmotionManager.OnDodgeEvent(emotionHandler);
            GetDodgeAnim(2, 0.15f);
            ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
            .GetCombatTextEffect("Dodge", transform.position);
            return; // No damage taken.
        }

        // Apply the final damage to the player's health.
        hpInforSO.OnChangeHPEvent?.Invoke(-finalDamage);
        animator.SetTrigger("Hit");
        Vector3 offset = new Vector3(-1, 0, 0);
        ObjectPoolManager.GetPoolingObject<HitEffectManager>()?
        .GetHitEffect(transform.position + offset);

        ObjectPoolManager.GetPoolingObject<CombatTextManager>()?
        .GetCombatTextEffect((-finalDamage).ToString(), transform.position
                        , isOpposed: isOpposed, isCrit: isCrit);


    }

    void ResetEmotionChangeCounter(EmotionState emotion)
    {
        _timeSinceLastEmotionChange = 0;
    }

    void ActiveEmotionChange()
    {
        if (Utils.GetPercent(_characteristic.Chances[_currActiveEmotionCounter]))
        {
            _currActiveEmotionCounter = (_currActiveEmotionCounter + 1) % (_characteristic.Emotions.Count);
            emotionHandler.ChangeEmotion(_characteristic.Emotions[_currActiveEmotionCounter]);
        }
    }

    async void Death()
    {
	await UniTask.Delay(1500);
	animator.SetTrigger("Death");

	gameEndEventSO.RaiseEvent();
    }

    void OnGUI()
    {
        if (GUILayout.Button("DEATH"))
        {
		Death();
        }
    }
}
