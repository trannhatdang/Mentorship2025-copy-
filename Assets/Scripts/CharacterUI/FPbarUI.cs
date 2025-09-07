using System;
using System.Collections.Concurrent;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FPbarUI : MonoBehaviour
{
	[SerializeField] private Slider _mainFPSlider;
	[SerializeField] private Slider _effectFPSlider;
	[SerializeField] private FPInforSO _fpInforSO;

	// Changed this to be a speed value for smooth animation
	[Tooltip("How fast the effect slider catches up to the main slider.")]
	private float _effectCatchUpSpeed = 1f;
	// private bool _lockFPAnim = false;

	[SerializeField] private TextMeshProUGUI _curFPTxt;
	[SerializeField] private TextMeshProUGUI _maxFPTxt;

	private CancellationTokenSource _cancellationSource;

	
	private void OnEnable()
	{
		_fpInforSO.OnEndChangeFPEvent += UpdateFocusPointUI;

		_cancellationSource = new CancellationTokenSource();
	}

	private void OnDisable()
	{
		_fpInforSO.OnEndChangeFPEvent -= UpdateFocusPointUI;

		_cancellationSource?.Cancel();
		_cancellationSource?.Dispose();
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

		_curFPTxt.text = _fpInforSO.currentFP.ToString();
		_maxFPTxt.text = "/" + _fpInforSO.maxFP.ToString();
	}

	private void UpdateFocusPointUI()
	{
		// if (_lockFPAnim) return;

		float fpDifference = _mainFPSlider.value - _fpInforSO.currentFP;
		if (fpDifference > 0) // Descrease FP.
		{
			// Debug.Log("fp des");
			_effectFPSlider.value = _mainFPSlider.value;
			_mainFPSlider.value = _fpInforSO.currentFP;

			_cancellationSource?.Cancel();
			_cancellationSource = new CancellationTokenSource();

			_ = AnimateEffectSlider(_effectFPSlider, _cancellationSource.Token);
		}
		else if (fpDifference < 0) // Increase FP.
		{
			// When healing, both sliders should update instantly.
			// Debug.Log("fp inc");

			_cancellationSource?.Cancel();
			_cancellationSource = new CancellationTokenSource();

			_ = AnimateEffectSlider(_mainFPSlider, _cancellationSource.Token);
			// _mainFPSlider.value = _fpInforSO.currentFP;
			// _effectFPSlider.value = _mainFPSlider.value;
		}
		// If fpDifference is 0, do nothing.
		_curFPTxt.text = _fpInforSO.currentFP.ToString();
	}

	private async UniTask AnimateEffectSlider(Slider slid, CancellationToken cancellationToken)
	{
		var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, this.GetCancellationTokenOnDestroy());
		try
		{

			// _lockFPAnim = true;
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
				await UniTask.Yield(PlayerLoopTiming.Update, linkedCts.Token);
			}

			// Ensure the slider value is set exactly to the target at the end.
			slid.value = _fpInforSO.currentFP;
			// _lockFPAnim = false;
		}
		catch (OperationCanceledException)
		{
		}
		finally
		{
			linkedCts.Dispose();
		}
	}
}
