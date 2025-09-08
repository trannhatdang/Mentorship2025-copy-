using UnityEngine.UI;
using UnityEngine; 
using DG.Tweening;
public class EffectDetail : MonoBehaviour
{
    private Image _thisImage;
    private void Awake()
    {
        _thisImage = GetComponent<Image>();
    }

    public void ToggleEffectDetail(bool isOn)
    {
        if (isOn)
        {
            _thisImage.DOFade(1, 0.5f);
        }
        else
        {
            _thisImage.DOFade(0, 0.5f);
        }
    }
}
