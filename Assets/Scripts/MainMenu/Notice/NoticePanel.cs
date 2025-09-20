using UnityEngine;
using TMPro;
using Cysharp.Threading.Tasks;
using UnityEngine.UI;
using DG.Tweening;

public class NoticePanel : MonoBehaviour
{
	[SerializeField] TMP_Text _noticeText;
	[SerializeField] Image _img;

	void Start()
	{
		_img = GetComponent<Image>();
	}

	public async void RaiseNotice(string input)
	{
		_img.color = Color.white;
		_noticeText.color = Color.white;
		gameObject.SetActive(true);
		
		_noticeText.text = input;

		await UniTask.Delay(500);

		_img.DOColor(Color.clear, 0.25f).SetEase(Ease.InQuad);
		_noticeText.DOColor(Color.clear, 0.25f).SetEase(Ease.InQuad)
			.OnComplete(() => 
					{
						gameObject.SetActive(false);
						_noticeText.text = "";
					});
	}

}
