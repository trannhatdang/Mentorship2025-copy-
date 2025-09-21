using Cysharp.Threading.Tasks;
using UnityEngine;

public class NewGameButton : MonoBehaviour
{
    public GameObject panel;
    public PlayAudioEventSO playAudioEventSO;
    public OneShotAudioClipSO buttonSFX;
    public async void StartGame(int sceneNum)
    {
        panel.SetActive(true);
        playAudioEventSO.RaiseEvent(buttonSFX);
        await UniTask.Delay(500);
        LoadSceneHandler.LoadSceneByIndex(sceneNum);
    }
}
