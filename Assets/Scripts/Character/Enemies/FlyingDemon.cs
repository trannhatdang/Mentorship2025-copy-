using UnityEngine;

public class FlyingDemon : EnemyBase
{
	private bool _prepareFear = false;
	private bool _horrified = false;
	[SerializeField] VoidEventChannelSO _onMissedAttack;

	protected override void OnEnable()
	{
		base.OnEnable();
		emotionHandler.emotionStateEventChannelSO.EventChannel += OnEmotionChange;
		_onMissedAttack.EventChannel += OnMissedAttack;
	}
	protected override void OnDisable()
	{
		base.OnDisable();
		emotionHandler.emotionStateEventChannelSO.EventChannel -= OnEmotionChange;
		_onMissedAttack.EventChannel -= OnMissedAttack;
	}
	protected override void Awake()
	{
		base.Awake();
		charStatSO.SetStat(CharStat.ATK, 5, init: true);
		charStatSO.SetStat(CharStat.DEF, 30, init: true);
		charStatSO.SetStat(CharStat.Dodge, 15, init: true);
		charStatSO.SetStat(CharStat.Crit, 30, init: true);
	}
	public override void TurnBeginSkill()
	{
		if(_prepareFear)
		{
			emotionHandler.ChangeEmotion(EmotionState.Fear);
			_passiveEventChannel.RaiseEvent("PrepareFear", false);
			_passiveEventChannel.RaiseEvent("Horrified", true);
			_prepareFear = false;
		}
		else if(emotionHandler.currentEmotion.GetCurrentEmotion() != EmotionState.Fear && Random.Range(0, 4) == 0)
		{
			_passiveEventChannel.RaiseEvent("PrepareFear", true);
			_prepareFear = true;
		}
	}

	public override void TurnEndSkill()
	{
	}
	public override void BeforeHitSkill(bool isOpposed, bool isCrit, EmotionState hitState)
	{
		if(_prepareFear && (hitState == EmotionState.Anger || isCrit))
		{
			_prepareFear = false;
			_passiveEventChannel.RaiseEvent("PrepareFear", false);
		}
	}
	public override void Attack()
	{
		if (!canATK) return;
		float modifier = 1.0f;

		if(_horrified)
		{
			modifier = 20.0f;
		}

		canATK = false;
		// Implement the logic for enemy attack.
		animator.SetTrigger("Attack");
		OnAttackEvent?.Invoke(charStatSO.GetStat(CharStat.ATK) * modifier
				, emotionHandler.currentEmotion.GetCurrentEmotion());

		canATK = true;
	}

	void OnEmotionChange(EmotionState emotionState)
	{
		if(emotionState == EmotionState.Fear)
		{
			_horrified = true;
			_passiveEventChannel.RaiseEvent("Horrified", true);
			_passiveEventChannel.RaiseEvent("PrepareFear", false);
		}
	}

	void OnMissedAttack()
	{
		if(_horrified)
		{
			_horrified = false;
			emotionHandler.ChangeEmotion(EmotionState.Neutral);
			_passiveEventChannel.RaiseEvent("Horrified", false);
		}
	}
}
