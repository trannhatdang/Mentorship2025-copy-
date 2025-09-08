using UnityEngine;
using UnityEngine.EventSystems;

public class BaseEffectIcon : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private PlayableListInforSO _playableListInforSO;
    [SerializeField] private GameObject _effectDetail;

    private ICardEffect _effectData;
    private int _remainingRounds;

    // Init the icon with effect data
    public void Init(ICardEffect effectData)
    {
        _effectData = effectData;
        _remainingRounds = effectData.remainingRounds;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        _effectDetail.SetActive(true);
        var effectDetailComponent = _effectDetail.GetComponent<EffectDetail>();
        if (effectDetailComponent != null)
        {
            effectDetailComponent.UpdateDetail(_effectData.GetType().Name, _remainingRounds);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _effectDetail.SetActive(false);
    }
}
