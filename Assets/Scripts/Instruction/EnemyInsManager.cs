using UnityEngine;

public class EnemyInsManager : InstructionManager
{
    [SerializeField] private WindowPopupIns _windowPopup;

    private string _content = "Challenge Again: A greater trial for a greater prize.";
    public override void GetInstruction()
    {
        base.GetInstruction();
        _windowPopup.DisplayContent(_content);
        (_windowPopup.transform as RectTransform).position = (insList[0].transform as RectTransform).position;
        _windowPopup.gameObject.SetActive(true);

    }
    public void SetContent(string content)
    {
        _content = content;
    }
    public override void EndInstruction()
    {
        base.EndInstruction();
        _windowPopup.gameObject.SetActive(false);
        
    }
    protected override void Start()
    {
        // if (GameConfig.IsFirstWinEnemy && _stageSlotInfoSO.newStageLv == 1)
        // {
        //     GetInstruction();
        // }
        // else
        // {
        //     panel.ActivePanel(false);
        //     panel.gameObject.SetActive(false);
        //     _windowPopup.gameObject.SetActive(false);
        // }
    }
}
