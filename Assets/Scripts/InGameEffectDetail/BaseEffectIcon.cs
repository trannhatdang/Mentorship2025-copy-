using UnityEngine;
using UnityEngine.EventSystems;

public class BaseEffectIcon : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private PlayableListInforSO _playableListInforSO;
    [SerializeField] private GameObject _effectDetail;

    public void OnPointerEnter(PointerEventData eventData)
    {
        _effectDetail.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _effectDetail.SetActive(false);
    }
}
