using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Cysharp.Threading.Tasks;
using TMPro;

public class DialogueBox : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
	[SerializeField] private TMP_Text _textToCrawl;
	[SerializeField] private TMP_Text _name;
	private bool _skipped = false;

	void Start()
	{
		_skipped = false;
	}

	public async UniTask PlayDialogue(Dialogue _dialogue)
	{
		string _text = _dialogue.Text;
		_name.text = _dialogue.SpeakerName;
		_textToCrawl.text = "";
		await UniTask.Delay(120);

		foreach (char word in _text)
		{
			if(_skipped) 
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

		_textToCrawl.text = _text;

		while(true)
		{
			if(_skipped) break;
			await UniTask.NextFrame();
		}
	}
	public void OnPointerDown(PointerEventData eventData)
	{
		_skipped = true;
	}
	public void OnPointerUp(PointerEventData eventData)
	{
		_skipped = false;
	}
}
