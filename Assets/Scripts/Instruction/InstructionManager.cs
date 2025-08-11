using System.Collections.Generic;
using UnityEngine;


public class InstructionManager : MonoBehaviour
{
    [Header("Overview Ins")]
    [SerializeField] private List<InsElem> _insList = new List<InsElem>();

    [Header("Enemy Ins")]
    [SerializeField] private List<InsElem> _enemyInsList = new List<InsElem>();
    private int _curIns = 0;
    // private Canvas _canvas;
    private Transform _parent;
    [SerializeField] private InstructPanel _panel;
    [SerializeField] private VoidEventChannelSO _getInstructionEventSO;
    [SerializeField] private VoidEventChannelSO _endInstructionEventSO;
    private void Awake()
    {
        // _canvas = GetComponent<Canvas>();
    }
    private void OnEnable()
    {
        _getInstructionEventSO.EventChannel += GetInstruction;
        _endInstructionEventSO.EventChannel += EndInstruction;
    }
    private void OnDisable() {
        _getInstructionEventSO.EventChannel -= GetInstruction;
        _endInstructionEventSO.EventChannel -= EndInstruction;
    }
    private void Start()
    {
        if (GameConfig.IsFirstGame)
        {
            GetInstruction();
            // GameConfig.IsFirstGame = false;
        }
        else
        {
            _panel.ActivePanel(false);
            _panel.gameObject.SetActive(false);
        }
    }
    public void GetInstruction()
    {
        // if (_curIns >= _insList.Count)
        // {
        //     _panel.gameObject.SetActive(false);
        //     return;
        // }

        // _panel.gameObject.SetActive(true);
        // _parent = _insList[_curIns].transform.parent;
        // _insList[_curIns].transform.SetParent(_panel.gameObject.transform);
        // _insList[_curIns].ActiveIns();

        if (_insList.Count == 0)
        {
            _panel.gameObject.SetActive(false);
            return;
        }

        _panel.gameObject.SetActive(true);
        _parent = _insList[0].transform.parent;
        _insList[0].transform.SetParent(_panel.gameObject.transform);
        _insList[0].ActiveIns();

    }
    public void EndInstruction()
    {

        // if (_curIns >= _insList.Count)
        // {
        //     _panel.gameObject.SetActive(false);
        //     return;
        // }
        // _insList[_curIns].transform.SetParent(_parent);
        // _curIns++;
        
        if (_insList.Count == 0)
        {
            _panel.gameObject.SetActive(false);
            return;
        }
        _insList[0].transform.SetParent(_parent);
        _insList.RemoveAt(0);
    }
}
