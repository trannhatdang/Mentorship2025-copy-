using System;
using TMPro;
using UnityEngine;
public static class UpdateCardUIEvent
{
    public static Action<int> maxNumAction, curNumAction;
    public static Action reduceCurNumAction;
    public static void UpdateMaxNum(int maxNum)
    {
        maxNumAction?.Invoke(maxNum);
    }
    public static void UpdateCurNum(int curNum)
    {
        curNumAction?.Invoke(curNum);
    }
    public static void ReduceCurNum()
    {
        reduceCurNumAction?.Invoke();
    }
}
public class CardCountUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _curNumTxt, _maxNumTxt;
    private int _curNum = 0;
    private void OnEnable()
    {
        UpdateCardUIEvent.maxNumAction += UpdateMaxNumUI;
        UpdateCardUIEvent.curNumAction += UpdateCurNumUI;
        UpdateCardUIEvent.reduceCurNumAction += ReduceCurNumUI;
    }
    private void OnDisable()
    {
        UpdateCardUIEvent.maxNumAction -= UpdateMaxNumUI;
        UpdateCardUIEvent.curNumAction -= UpdateCurNumUI;
        UpdateCardUIEvent.reduceCurNumAction -= ReduceCurNumUI;
    }

    private void UpdateMaxNumUI(int maxNum)
    {
        _maxNumTxt.text = "/" + maxNum.ToString();
    }
    private void UpdateCurNumUI(int curNum)
    {
        _curNum = curNum;
        _curNumTxt.text = curNum.ToString();
    }
    private void ReduceCurNumUI()
    {
        _curNum--;
        if (_curNum < 0)
        {
            _curNum = 0;
            return;
        }
        _curNumTxt.text = _curNum.ToString();
    }
}
