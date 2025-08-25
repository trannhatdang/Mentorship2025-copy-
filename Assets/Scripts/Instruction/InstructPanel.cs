using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class InstructPanel : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private InstructionManager _insManager;
    [SerializeField] private TextMeshProUGUI _text;
    public bool _isActive = false;

    // Ref in InsElem class.
    [SerializeField] private BoolEventChannelSO _activeInsEventSO;
    private void Awake()
    {
        _activeInsEventSO.EventChannel += ActivePanel;
    }
    private void OnDestroy() {
        _activeInsEventSO.EventChannel -= ActivePanel;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        //Debug.Log("click");
        if (_isActive)
        {
            //Debug.Log("is active");
            _insManager.EndInstruction();
            _insManager.GetInstruction();
        }
    }
    public void ActivePanel(bool val = true)
    {
        _text.gameObject.SetActive(val);
        _isActive = val;
        //Debug.Log("call method active");
    }
}
