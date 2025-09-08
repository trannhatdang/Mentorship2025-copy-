using UnityEngine.UI;
using UnityEngine; 
using DG.Tweening;
using TMPro;
public class EffectDetail : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI effectNameText;
    [SerializeField] TextMeshProUGUI effectRemainingRoundText;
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

    public void UpdateDetail(string effectName, int remainingRounds)
    {
        effectNameText.text = effectName;
        effectRemainingRoundText.text = remainingRounds.ToString();
    }
}
