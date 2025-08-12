using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class InstructPanel : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private InstructionManager _insManager;
    [SerializeField] private TextMeshProUGUI _text;
    private bool _isActive = false;

    // Ref in InsElem class.
    [SerializeField] private BoolEventChannelSO _activeInsEventSO;
    private void Start()
    {
        _activeInsEventSO.EventChannel += ActivePanel;
    }
    private void OnDestroy() {
        _activeInsEventSO.EventChannel -= ActivePanel;
    }
    public void OnPointerClick(PointerEventData eventData)
    {

        if (_isActive)
        {
            _insManager.EndInstruction();
            _insManager.GetInstruction();
        }
    }
    public void ActivePanel(bool val = true)
    {
        _text.gameObject.SetActive(val);
        _isActive = val;

    }
}
