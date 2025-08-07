using UnityEngine;
using TMPro;

public abstract class NormalStats : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] protected EmotionPointSO _stats;
    [SerializeField] TMP_Text _statText;
    private int _stat;

    void Start()
    {
	_stat = GetStat();
	_statText.text = _stat.ToString();
    }


    protected abstract int GetStat();
}
