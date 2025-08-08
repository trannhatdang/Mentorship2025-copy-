using UnityEngine;

public class StageSelect : MonoBehaviour
{
	// Ref in StageSelect.
	[SerializeField] private VoidEventChannelSO _onCloseStageSelectEventSO;
	public void SelectStage(int num)
	{
		LoadSceneHandler.LoadSceneByIndex(num);
	}
	public void CloseSelectStage()
	{
		_onCloseStageSelectEventSO.RaiseEvent();
	}
}
