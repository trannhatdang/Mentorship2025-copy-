using UnityEngine;
using UnityEngine.EventSystems;

public class BaseEffectIcon : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private VoidEventChannelSO _onTurnStartEventChannel;
    [SerializeField] private PlayableListInforSO _playableListInforSO;
    [SerializeField] private GameObject _effectDetail;

    private ICardEffect _effectData;

    protected virtual void OnEnable()
    {
        _onTurnStartEventChannel.EventChannel += OnTurnStart;
    }
    protected virtual void OnDisable()
    {
        _onTurnStartEventChannel.EventChannel -= OnTurnStart;
    }
    public virtual void OnTurnStart()
    {
        if (_effectData.isExpired)
        {
            Destroy(this.gameObject);
        }
    }
    // Init the icon with effect data
    public void Init(ICardEffect effectData)
    {
        _effectData = effectData;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        _effectDetail.SetActive(true);
        var effectDetailComponent = _effectDetail.GetComponent<EffectDetail>();
        if (effectDetailComponent != null)
        {
            effectDetailComponent.UpdateDetail(_effectData.ToStringEffect());
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _effectDetail.SetActive(false);
    }

    public void SetEffectDetailPanel(GameObject effectDetailPanel)
    {
        _effectDetail = effectDetailPanel;
    }
}
