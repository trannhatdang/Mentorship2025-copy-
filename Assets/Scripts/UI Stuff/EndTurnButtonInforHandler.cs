using System;
using System.Runtime.InteropServices.WindowsRuntime;
using TMPro;
using UnityEngine;
public static class EndTurnInfoEvent
{
    public static Action<bool> EventChannel;
    public static void RaiseEvent(bool arg = true)
    {
        EventChannel?.Invoke(arg);
    }
}
public class EndTurnButtonInforHandler : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;
    private void Start()
    {
        _text.gameObject.SetActive(false);
    }
    private void OnEnable()
    {
        EndTurnInfoEvent.EventChannel += DisplayText;
    }
    private void OnDisable()
    {
        EndTurnInfoEvent.EventChannel -= DisplayText;
    }
    private void DisplayText(bool isActive = true)
    {
        _text.gameObject.SetActive(isActive);
    }
    public void ToggleText()
    {
        _text.gameObject.SetActive(!_text.gameObject.activeSelf);
    }
}
