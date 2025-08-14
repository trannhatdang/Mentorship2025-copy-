using UnityEngine;

public class NotiPanel : MonoBehaviour
{
    [SerializeField] private GameObject _notiPanel;
    [SerializeField] private GameObject _arrowIns;
    private static bool IsNoti = true;
    private void Start()
    {
        if (IsNoti)
        {
            _notiPanel.SetActive(true);
            IsNoti = false;
        }
        else
        {
            _notiPanel.SetActive(false);
            _arrowIns.SetActive(false);
        }
    }
}
