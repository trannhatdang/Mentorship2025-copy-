using System.Collections.Generic;
using UnityEngine;

public class StageSelect : MonoBehaviour
{
	// Ref in CharInBed.
	[SerializeField] private VoidEventChannelSO _onCloseStageSelectEventSO;
	[SerializeField] private StageSlotInfoSO _stageSlotInfoSO;
	private void Awake() {
		_stageSlotInfoSO.isLock = false;
	}
	public void SelectStage(int num)
	{
		LoadSceneHandler.LoadSceneByIndex(num);
	}
	public void CloseSelectStage()
	{
		_onCloseStageSelectEventSO.RaiseEvent();
	}
}
