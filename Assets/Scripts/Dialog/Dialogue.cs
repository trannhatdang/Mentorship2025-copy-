using System;
using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;
using TMPro;

public class DialogueBox : MonoBehaviour
{
	[SerializeField] private float _speed = 1;
	[SerializeField] private TMP_Text _textToCrawl;
	[SerializeField] private Button _button;

	void Start()
	{
		if(_speed <= 0)
		{
			_speed = 1;
		}
		_textToCrawl = GetComponentInChildren<TMP_Text>();
		_button = GetComponentInChildren<Button>();
	}

	void OnEnable()
	{
		StartText();
	}

	private async void StartText()
	{
		await WaitForTextGrab();
		_button.interactable = false;
		await TextSlowCrawl();
		_button.interactable = true;
	}
	private UniTask WaitForTextGrab()
	{
		while (true)
		{
			if (_textToCrawl && _button)
			{
				break;
			}
		}
		return UniTask.CompletedTask;
	}
	public async UniTask TextSlowCrawl()
	{
		string _text = _textToCrawl.text;
		_textToCrawl.text = "";

		foreach (char word in _text)
		{
			_textToCrawl.text += word;
			await UniTask.Delay(TimeSpan.FromSeconds(1 / _speed), ignoreTimeScale: false);
		}
		await UniTask.NextFrame();
	}
}
