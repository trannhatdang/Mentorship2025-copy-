using TMPro;
using UnityEngine;

public class ViewRatioObj : MonoBehaviour
{
    private GameObject _card;
    [SerializeField] private TextMeshProUGUI _ratioTxt;
    public void Init(GameObject card, float ratio)
    {
        _card = card;
        _card.transform.SetParent(transform);
        _card.transform.SetAsFirstSibling();
        (_card.transform as RectTransform).localScale = Vector3.one;
        (_card.transform as RectTransform).localPosition = Vector3.zero;
        _card.SetActive(true);
        _ratioTxt.text = ratio.ToString() + "%";
    }
}
