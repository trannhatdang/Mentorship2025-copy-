using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StageSlot : MonoBehaviour
{
    [SerializeField] private GameObject _fadeObj;
    private Button _chooseButton;
    [SerializeField] protected StageSlotInfoSO _stageSlotInfoSO;
    [SerializeField] private TextMeshProUGUI _nameTxt;
    private void Awake()
    {
        _chooseButton = GetComponent<Button>();
    }
    private void OnEnable()
    {
        if (_stageSlotInfoSO.isLock) LockStage();
        else UnlockStage();

        UpdateName();
    }
    public void LockStage()
    {
        _fadeObj.SetActive(true);
        _chooseButton.enabled = false;
    }
    public void UnlockStage()
    {
        _fadeObj.SetActive(false);
        _chooseButton.enabled = true;
    }
    private void UpdateName()
    {
        _nameTxt.text = _stageSlotInfoSO.newStageLv == 0?
                        _stageSlotInfoSO.nameEnemy 
                        : _stageSlotInfoSO.nameEnemy + " +" + _stageSlotInfoSO.newStageLv.ToString();
    }
}
