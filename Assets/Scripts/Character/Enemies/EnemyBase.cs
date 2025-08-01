using CustomObjectPool;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class EnemyBase : CharacterBase
{
    protected override void Awake()
    {
        base.Awake();
        charStatSO.SetStat(CharStat.ATK, 20);
        charStatSO.SetStat(CharStat.DEF, 7);
        charStatSO.SetStat(CharStat.Dodge, 10);
        charStatSO.SetStat(CharStat.Crit, 30);
    }
    public override void Attack()
    {
        // Implement the logic for enemy attack.
        Debug.Log("Enemy attacks!");
        OnAttackEvent?.Invoke(charStatSO.GetStat(CharStat.ATK)
                        , emotionHandler.currentEmotion.GetCurrentEmotion());
    }

    public async override void BeginTurn()
    {
        // Implement the logic for beginning the enemy's turn.
        ActiveEmotionChange();
        Debug.Log("Enemy's turn begins.");
        await UniTask.Delay(2000);
        Attack();
        await UniTask.Delay(1000);
        EndTurn();
    }

    public override void EndTurn()
    {
        // Handle end of turn logic for the enemy.

        turnEndEventSO.RaiseEvent();
    }

    public override void GetHit(float inDamage, EmotionState emotionState)
    {
        // Implement the logic for when the enemy gets hit.
        Debug.Log("Enemy got hit!");

        EmotionManager.OnHitEvent(emotionHandler);

        float finalDamage = OnHitEvent?.Invoke(inDamage, emotionState) ?? inDamage;

        // Check crit.
        if (Utils.GetPercent(charStatSO.GetStat(CharStat.Crit)))
        {
            // Increase damage by 25%.
            finalDamage += finalDamage * (GameConfig.CritIncDam / 100f);
            Debug.Log("Critical hit!");
        }

        // Check dodge.
        if (Utils.GetPercent(charStatSO.GetStat(CharStat.Dodge)))
        {
            // Player dodged the attack.
            Debug.Log("Player dodged the attack!");
            EmotionManager.OnDodgeEvent(emotionHandler);
            return; // No damage taken.
        }

        // Apply the final damage to the player's health.
        hpInforSO.OnChangeHPEvent?.Invoke(-finalDamage);
        animator.SetTrigger("Hit");
        Vector3 offset = new Vector3(-1, 0, 0);
        ObjectPoolManager.GetPoolingObject<HitEffectManager>() ?
        .GetHitEffect(transform.position + offset);
    }

    void ActiveEmotionChange()
    {

    }

    void OnGUI()
    {
        if (GUILayout.Button("gethit"))
        {
            GetHit(10, EmotionState.Neutral);
        }
    }
}
