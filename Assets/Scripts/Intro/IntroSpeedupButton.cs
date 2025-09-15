using TMPro;
using UnityEngine;

public class IntroSpeedupButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _speedNumTxt;

    // Ref in IntroHandler.
    [SerializeField] private FloatEventChannelSO _onSpeedupIntroEventSO;
    private float _speed = 1f;
    private const float _maxSpeed = 4f;
    private const float _minSpeed = 1f;
    private const float _deltaSpeed = 0.5f;
    public void Speedup()
    {

        _speed = _speed < _maxSpeed ? _speed + _deltaSpeed : _minSpeed;
        _onSpeedupIntroEventSO.RaiseEvent(_speed);
        UpdateSpeedUI();
    }
    private void UpdateSpeedUI()
    {
        _speedNumTxt.text = _speed.ToString();
    }

}
