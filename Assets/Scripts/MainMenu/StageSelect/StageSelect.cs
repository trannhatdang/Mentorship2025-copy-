using UnityEngine;

public class StageSelect : MonoBehaviour
{
	public void SelectStage(int num)
	{
		LoadSceneHandler.LoadSceneByIndex(num);
	}
}
