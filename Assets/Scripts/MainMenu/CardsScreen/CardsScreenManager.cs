using UnityEngine;
using DG.Tweening;

public class CardsScreenManager : MonoBehaviour
{
	private bool _lock = false;
	public void ChangeTab(int id)
	{
		if(_lock)
		{
			return;
		}

		_lock = true;
		Vector3 pos = (transform as RectTransform).position;
		
		(transform as RectTransform)
			.DOMove(new Vector3(id * -Screen.width + Screen.width, pos.y, pos.z), .5f)
			.SetEase(Ease.OutQuad)
			.OnComplete(() => 
				{
					_lock = false;
				});
	}
}
