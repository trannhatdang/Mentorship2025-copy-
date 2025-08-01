using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class FPbarUI : MonoBehaviour
{
	[SerializeField] private Slider _mainFPSlider;
    [SerializeField] private Slider _effectFPSlider;
    [SerializeField] private FPInforSO _fpInforSO;

    // Changed this to be a speed value for smooth animation
    [Tooltip("How fast the effect slider catches up to the main slider.")]
    [SerializeField] private float _effectCatchUpSpeed = 0.01f;
	private bool _lockFPAnim = false;

    private void OnEnable()
	{
		_fpInforSO.OnEndChangeFPEvent += UpdateFocusPointUI;
	}

    private void OnDisable()
    {
        _fpInforSO.OnEndChangeFPEvent -= UpdateFocusPointUI;
    }

    private void Start()
    {
        Init();
    }

    private void Init()
    {
        _mainFPSlider.maxValue = _fpInforSO.maxFP;
        _effectFPSlider.maxValue = _fpInforSO.maxFP;
        _mainFPSlider.value = _fpInforSO.currentFP;
        _effectFPSlider.value = _fpInforSO.currentFP;
    }

    private async void UpdateFocusPointUI()
    {
		if (_lockFPAnim) return;

        float fpDifference = _mainFPSlider.value - _fpInforSO.currentFP;
		if (fpDifference > 0) // Descrease FP.
		{
			_mainFPSlider.value = _fpInforSO.currentFP;
			await AnimateEffectSlider(_effectFPSlider);
		}
		else if (fpDifference < 0) // Increase FP.
		{
			// When healing, both sliders should update instantly.
			await AnimateEffectSlider(_mainFPSlider);
			_effectFPSlider.value = _mainFPSlider.value;
        }
        // If fpDifference is 0, do nothing.
    }

    private async UniTask AnimateEffectSlider(Slider slid)
    {
		try
		{
			_lockFPAnim = true;
			// Animate until the slider is very close to the target value.
			while (Mathf.Abs(slid.value - _fpInforSO.currentFP) > 0.01f)
			{
				// Move towards the target value smoothly and frame-rate independently.
				slid.value = Mathf.MoveTowards(
					slid.value,
					_fpInforSO.currentFP,
					_effectCatchUpSpeed * Time.deltaTime * _fpInforSO.maxFP
				);

				// Wait for the next frame.
				await UniTask.WaitForEndOfFrame(cancellationToken: this.GetCancellationTokenOnDestroy());
			}

			// Ensure the slider value is set exactly to the target at the end.
			slid.value = _fpInforSO.currentFP;
			_lockFPAnim = false;
        }
		catch (OperationCanceledException)
		{
			Debug.Log("FP bar animation was cancelled.");
		}
    }
}
