using TMPro;
using UnityEngine;

public class WindowPopupIns : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _content;
    public void DisplayContent(string cont)
    {
        _content.text = cont;
    }
}
