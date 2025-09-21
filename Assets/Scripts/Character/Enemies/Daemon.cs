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
		switch(_counter % 3)
		{
			case 0:
				charStatSO.SetStat(CharStat.ATK, _ogATK * .1f);
				break;
			case 1:
				charStatSO.SetStat(CharStat.DEF, _ogDEF * .1f);
				break;
			case 2:
				charStatSO.SetStat(CharStat.Dodge, _ogDODGE * .01f);
				break;
			default:
				Debug.Log("something wrong in daemon");
				break;
		}
		// if (_counter % 3 == 0)
		HandleAtkRequest();
	}

	protected override void TurnEndSkill()
	{
		_counter++;
	}
}
