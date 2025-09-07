using UnityEngine;

public class OptionsButtons : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] GameObject _panel;

    public virtual void Toggle(bool val)
    {
        _panel.SetActive(val);
        if (val)
        {
            _panel.transform.parent.SetAsLastSibling();
        }
    }
    private void OnDestroy() {
        Debug.LogWarning("back Button");
    }
}
