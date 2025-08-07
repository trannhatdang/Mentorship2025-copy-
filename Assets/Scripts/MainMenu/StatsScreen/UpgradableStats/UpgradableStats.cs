using UnityEngine;

public abstract class UpgradableStats : MonoBehaviour
{
	[SerializeField] protected EmotionPointSO _stats;
	[SerializeField] GameObject _block;
	private int _stat;
	

	void Start()
	{
		_stat = GetStat();

	}

	protected abstract int GetStat();
}
