using TMPro;
using UnityEngine;

public class EndTurnButton : MonoBehaviour
{

    [SerializeField] private VoidEventChannelSO _onPlayerEndTurnEventSO;
    [SerializeField] private BoolEventChannelSO _onEndTurnWithoutUseCardEventSO;
    [SerializeField] private TextMeshProUGUI _buttonText;
    [SerializeField] private FPInforSO _fpInforSO;
    private void Awake() {
        _onEndTurnWithoutUseCardEventSO.EventChannel += DisplayTxtWithoutUseCard;
    }
    private void OnDestroy() {
        _onEndTurnWithoutUseCardEventSO.EventChannel -= DisplayTxtWithoutUseCard;
    }
    public void EndTurn()
    {
        _onPlayerEndTurnEventSO.RaiseEvent();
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
}
