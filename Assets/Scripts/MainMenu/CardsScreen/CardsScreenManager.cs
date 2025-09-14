using UnityEngine;
using DG.Tweening;

public class CardsScreenManager : MonoBehaviour
{
	public void ChangeTab(int id)
	{
		Vector3 pos = (transform as RectTransform).position;
		(transform as RectTransform).DOMove(new Vector3(id * -1920 + 1920, pos.y, pos.z), .5f).SetEase(Ease.OutQuad);
	}
}
