using UnityEngine;

public class DodgeStatScreen : NormalStats
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override int GetStat()
    {
	    return (int)_stats.BaseDodge;

    }
}
