using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Cysharp.Threading.Tasks;
using TMPro;

public class DialogueBox : MonoBehaviour, IPointerDownHandler
{
	[SerializeField] private TMP_Text _textToCrawl;
	[SerializeField] private TMP_Text _name;
	private bool _skipped = false;
	private bool _inTextBox = false;

	void Start()
	{
		_skipped = false;
	}

	public async UniTask PlayDialogue(Dialogue _dialogue)
	{
		string _text = _dialogue.Text;

		if(_dialogue.DelayInFrames <= 0)
		{
			_skipped = true;
		}
		if(_dialogue.Type == DialogueType.EXTENDS)
		{
			_skipped = true;
			_textToCrawl.text = _textToCrawl.text + " " + _text;
		}
		else if(_name)
		{
			_name.text = _dialogue.SpeakerName;
			_textToCrawl.text = "";
		}
		else if(_dialogue.SpeakerName.Length > 0)
		{
			_textToCrawl.text = _dialogue.SpeakerName + ": ";
		}

		await UniTask.NextFrame();

		foreach (char word in _text)
		{
			if(_skipped && _inTextBox) 
			{
				break;
			}

			_textToCrawl.text += word;
			for(int i = 0; i < _dialogue.DelayInFrames; ++i)
			{
				
				if(_dialogue.Skippable && _skipped)
				{
					break;
				}

				await UniTask.NextFrame();
			}
		}

		if(_name)
		{
			_textToCrawl.text = _text;
		}
		else if(_dialogue.SpeakerName.Length > 0)
		{
			_textToCrawl.text = _dialogue.SpeakerName + ": " + _text;
		}

		await UniTask.NextFrame();
		while(true)
		{
			if(_skipped) break;
			await UniTask.NextFrame();
		}
		await UniTask.NextFrame();

	}
	public void OnPointerDown(PointerEventData eventData)
	{
		_skipped = true;
		UnSkip();
	}
	async void UnSkip()
	{
		await UniTask.NextFrame();
		_skipped = false;
	}
}
