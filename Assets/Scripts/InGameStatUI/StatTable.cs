using UnityEngine;
using DG.Tweening;
using System;
using Unity.VisualScripting;
using TMPro;
public class StatTable : MonoBehaviour
{
    [Header("Stat SO")]
    [SerializeField] CharStatSO playerStatSO;
    [SerializeField] CharStatSO enemyStatSO;
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI playerATKText;
    [SerializeField] private TextMeshProUGUI playerDEFText;
    [SerializeField] private TextMeshProUGUI playerDODGEText;
    [SerializeField] private TextMeshProUGUI playerCRITText;
    [SerializeField] private TextMeshProUGUI enemyATKText;
    [SerializeField] private TextMeshProUGUI enemyDEFText;
    [SerializeField] private TextMeshProUGUI enemyDODGEText;
    [SerializeField] private TextMeshProUGUI enemyCRITText;

    private RectTransform _rectTransform;
    void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();

    }
    public void ToggleStatTable(bool status)
    {
        if (status)
        {
            UpdatePlayableStats();
            _rectTransform.DOAnchorPosX(0f, 1f).SetEase(Ease.OutBack);
        }
        else
        {
            _rectTransform.DOAnchorPosX(1700f, 1f).SetEase(Ease.OutBack);
        }
    }
    private void UpdatePlayableStats()
    {
        playerATKText.text = playerStatSO.GetStat(CharStat.ATK).ToString();
        playerDEFText.text = playerStatSO.GetStat(CharStat.DEF).ToString();
        playerDODGEText.text = playerStatSO.GetStat(CharStat.Dodge).ToString() + "%";
        playerCRITText.text = playerStatSO.GetStat(CharStat.Crit).ToString() + "%";

        enemyATKText.text = enemyStatSO.GetStat(CharStat.ATK).ToString();
        enemyDEFText.text = enemyStatSO.GetStat(CharStat.DEF).ToString();
        enemyDODGEText.text = enemyStatSO.GetStat(CharStat.Dodge).ToString() + "%";
        enemyCRITText.text = enemyStatSO.GetStat(CharStat.Crit).ToString() + "%";
    }
}
