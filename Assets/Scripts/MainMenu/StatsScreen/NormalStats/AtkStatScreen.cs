using UnityEngine;

public class AtkStatScreen : NormalStats
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override int GetStat()
    {
	    return (int)_stats.BaseATK;

    }
}
