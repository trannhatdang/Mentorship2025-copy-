using System;
using System.Threading; // Required for CancellationTokenSource
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthbarUI : MonoBehaviour
{
    [SerializeField] private Slider _mainHPSlider;
    [SerializeField] private Slider _effectHPSlider;
    [SerializeField] private HPInforSO _hpInforSO;

    // Changed this to be a speed value for smooth animation
    [Tooltip("How fast the effect slider catches up to the main slider.")]
    [SerializeField] private float _effectCatchUpSpeed = 0.5f;

    private float _targetValueForEffectSlider;
    [SerializeField] private TextMeshProUGUI _curHpTxt;
    [SerializeField] private TextMeshProUGUI _maxHpTxt;
    
    // Used to manage the cancellation of the animation unitask of effect hp.
    private CancellationTokenSource _cancellationSource;

    private void OnEnable()
    {
        _hpInforSO.OnEndChangeHPEvent += UpdateHealthUI;

        // Initialize the cancellation source.
        _cancellationSource = new CancellationTokenSource();
    }

    private void OnDisable()
    {
        _hpInforSO.OnEndChangeHPEvent -= UpdateHealthUI;
        
        // Cancel and dispose to prevent memory leaks and dangling tasks.
        _cancellationSource?.Cancel();
        _cancellationSource?.Dispose();
    }

    private void Start()
    {
        Init();
    }

    private void Init()
    {
        _mainHPSlider.maxValue = _hpInforSO.maxHP;
        _effectHPSlider.maxValue = _hpInforSO.maxHP;
        _mainHPSlider.value = _hpInforSO.currentHP;
        _effectHPSlider.value = _hpInforSO.currentHP;

        _maxHpTxt.text = "/" + _hpInforSO.maxHP.ToString();
        _curHpTxt.text = _hpInforSO.currentHP.ToString();
    }

    private void UpdateHealthUI()
    {
        float healthDifference = _mainHPSlider.value - _hpInforSO.currentHP;

        if (healthDifference > 0) // Took damage.
        {
            _mainHPSlider.value = _hpInforSO.currentHP;
            _targetValueForEffectSlider = _hpInforSO.currentHP;

            // Cancel the previous task and start a new one.
            _cancellationSource?.Cancel(); // Cancel the old animation if it's running.
            _cancellationSource = new CancellationTokenSource(); // Create a new source for the new animation.
            _ = AnimateEffectSlider(_cancellationSource.Token); // Start the new animation.
        }
        else if (healthDifference < 0) // Healed
        {
            // When healing, both sliders should update instantly.
            _effectHPSlider.value = _hpInforSO.currentHP;
            _mainHPSlider.value = _hpInforSO.currentHP;
        }
        // If healthDifference is 0, do nothing.
        _curHpTxt.text = _hpInforSO.currentHP.ToString();
    }

    private async UniTask AnimateEffectSlider(CancellationToken cancellationToken)
    {
        // Combine the passed token with the object's destruction token.
        // This makes the task cancellable by either a new call or the object being destroyed.
        var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, this.GetCancellationTokenOnDestroy());

        try
        {
            // Animate until the slider is very close to the target value.
            while (Mathf.Abs(_effectHPSlider.value - _targetValueForEffectSlider) > 0.01f)
            {
                // Move towards the target value smoothly and frame-rate independently.
                _effectHPSlider.value = Mathf.MoveTowards(
                    _effectHPSlider.value, 
                    _targetValueForEffectSlider, 
                    _effectCatchUpSpeed * Time.deltaTime * _hpInforSO.maxHP
                );

                // Wait for the next frame.
                await UniTask.Yield(PlayerLoopTiming.Update, linkedCts.Token);
            }
            
            // Ensure the slider value is set exactly to the target at the end.
            _effectHPSlider.value = _targetValueForEffectSlider;
        }
        catch (OperationCanceledException)
        {
            Debug.Log("Health bar animation was cancelled.");
        }
        finally
        {
            linkedCts.Dispose();
        }
    }
}