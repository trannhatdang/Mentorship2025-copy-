using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class StatInfoPanel : MonoBehaviour
{
    private Image _statImage;
    void Awake()
    {
        _statImage = GetComponent<Image>();
    }
    public void ToggleStatInfoPanel(bool status)
    {
        if (status)
        {
            _statImage.DOFade(0.5f, 0.5f).SetEase(Ease.OutBack);
        }
        else
        {
            _statImage.DOFade(0f, 0.5f).SetEase(Ease.OutBack);
        }
    }
}
