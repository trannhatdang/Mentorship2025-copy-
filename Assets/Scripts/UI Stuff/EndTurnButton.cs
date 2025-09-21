using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndTurnButton : MonoBehaviour
{
    [SerializeField] private VoidEventChannelSO _onPlayerStartTurnEventSO;
    [SerializeField] private VoidEventChannelSO _onPlayerEndTurnEventSO;
    [SerializeField] private BoolEventChannelSO _onEndTurnWithoutUseCardEventSO;
    [SerializeField] private TextMeshProUGUI _buttonText;
    [SerializeField] private FPInforSO _fpInforSO;
    private Button _btn;
    private void Awake()
    {
        _btn = GetComponent<Button>();
        _onEndTurnWithoutUseCardEventSO.EventChannel += DisplayTxtWithoutUseCard;
        _onPlayerStartTurnEventSO.EventChannel += ActiveButton;
        _onPlayerEndTurnEventSO.EventChannel += InactiveButton;
    }
    private void OnDestroy()
    {
        _onEndTurnWithoutUseCardEventSO.EventChannel -= DisplayTxtWithoutUseCard;
        _onPlayerStartTurnEventSO.EventChannel -= ActiveButton;
        _onPlayerEndTurnEventSO.EventChannel -= InactiveButton;
    }
    private void DisplayTxtWithoutUseCard(bool val = true)
    {
        if (val)
        {
            
            _buttonText.text = "End turn +" + ((int)_fpInforSO.healFPIfNoUseCardAmount).ToString() + "fp";
        }
        else
        {
            _buttonText.text = "End turn";
        }

        
    }
    private void ActiveButton()
    {
        _btn.interactable = true;

    }
    private void InactiveButton()
    {
        _btn.interactable = false;

    }
}
