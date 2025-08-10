using UnityEngine;
using UnityEngine.UI;

public class StageSlot : MonoBehaviour
{
    [SerializeField] private GameObject _fadeObj;
    private Button _chooseButton;
    [SerializeField] private StageSlotInfoSO _stageSlotInfoSO;
    private void Awake()
    {
        _chooseButton = GetComponent<Button>();
    }
    private void OnEnable()
    {
        if (_stageSlotInfoSO.isLock) LockStage();
        else UnlockStage();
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

}
