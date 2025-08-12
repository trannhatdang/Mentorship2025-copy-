using System.Collections.Generic;
using UnityEngine;


public class InstructionManager : MonoBehaviour
{
    [Header("Overview Ins")]
    [SerializeField] protected List<InsElem> insList = new List<InsElem>();

    [Header("Enemy Ins")]
   

    // private Canvas canvas;
    protected Transform parent;
    [SerializeField] protected InstructPanel panel;

    // Ref in StageSlot.
    [SerializeField] protected VoidEventChannelSO getInstructionEventSO;
    [SerializeField] protected VoidEventChannelSO endInstructionEventSO;

    protected virtual void Awake()
    {
        // canvas = GetComponent<Canvas>();
    }
    protected virtual void OnEnable()
    {
        getInstructionEventSO.EventChannel += GetInstruction;
        endInstructionEventSO.EventChannel += EndInstruction;
    }
    protected virtual void OnDisable()
    {
        getInstructionEventSO.EventChannel -= GetInstruction;
        endInstructionEventSO.EventChannel -= EndInstruction;
    }
    protected virtual void Start()
    {
        if (GameConfig.IsFirstGame)
        {
            GetInstruction();
            // GameConfig.IsFirstGame = false;
        }
        else
        {
            panel.ActivePanel(false);
            panel.gameObject.SetActive(false);
        }
    }
    public virtual void GetInstruction()
    {
        if (insList.Count == 0)
        {
            panel.gameObject.SetActive(false);
            return;
        }

        panel.gameObject.SetActive(true);
        parent = insList[0].transform.parent;
        insList[0].transform.SetParent(panel.gameObject.transform);
        insList[0].ActiveIns();

    }
    public virtual void EndInstruction()
    {
        if (insList.Count == 0)
        {
            panel.gameObject.SetActive(false);
            return;
        }
        insList[0].transform.SetParent(parent);
        insList.RemoveAt(0);
    }

}
