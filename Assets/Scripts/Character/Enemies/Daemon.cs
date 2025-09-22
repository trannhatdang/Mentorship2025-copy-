using UnityEngine;
using CustomObjectPool;
using Cysharp.Threading.Tasks;

public class Daemon : EnemyBase
{
    private int _counter = 0;
    private float _ogATK = 0;
    private float _ogDEF = 0;
    private float _ogDODGE = 0;

    protected override void Awake()
    {
        base.Awake();
        charStatSO.SetStat(CharStat.ATK, 20 * stageSlotInfoSO.scaleDam, init: true);
        charStatSO.SetStat(CharStat.DEF, 20 * stageSlotInfoSO.scaleDam, init: true);
        charStatSO.SetStat(CharStat.Dodge, 15 * stageSlotInfoSO.scaleDam, init: true);
        charStatSO.SetStat(CharStat.Crit, 30 * stageSlotInfoSO.scaleDam, init: true);

        _ogATK = 20 * stageSlotInfoSO.scaleDam;
        _ogDEF = 20 * stageSlotInfoSO.scaleDam;
        _ogDODGE = 15 * stageSlotInfoSO.scaleDam;
    }

    protected override void TurnBeginSkill()
    {
        switch (_counter % 4)
        {
            case 0:
                // charStatSO.SetStat(CharStat.ATK, _ogATK * .1f);
                cardEffectController.AddEffect(new StatBoost(CharStat.ATK, _ogATK * .1f, BoostType.Percentage, 2));
                break;
            case 1:
                // charStatSO.SetStat(CharStat.DEF, _ogDEF * .1f);
                cardEffectController.AddEffect(new StatBoost(CharStat.DEF, _ogDEF * .1f, BoostType.Percentage, 2));
                break;
            case 2:
                // charStatSO.SetStat(CharStat.Dodge, _ogDODGE * .01f);
                cardEffectController.AddEffect(new StatBoost(CharStat.Dodge, _ogDODGE * .01f, BoostType.Percentage, 2));
                break;
            default:
                // Debug.Log("something wrong in daemon");
                cardEffectController.AddEffect(new StatBoost(CharStat.Crit, 20, BoostType.Percentage, 2));
                break;
        }

        if (_counter % 3 == 0)
        {
            cardEffectController.AddEffect(new StatBoost(CharStat.ATK, 3f * stageSlotInfoSO.scaleDam, BoostType.Percentage, 2));
            emotionHandler.Change2AngerEmotion();
        }
        else
        {
            Attack();
        }
    }

    protected override void TurnEndSkill()
    {
        _counter++;
    }
}
