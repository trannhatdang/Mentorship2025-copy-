using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialUIManager : MonoBehaviour
{
    [SerializeField] GameObject _tutorialPanel;
    [SerializeField] BoolEventChannelSO _statTutorialEC;

    private bool _toRunStatsTutorial = false;

    void OnEnable()
    {
	_statTutorialEC.EventChannel += _setRunStatsTutorial;
	SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
	_statTutorialEC.EventChannel -= _setRunStatsTutorial;
	SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    /*void OnGUI()
    {
        if(GUI.Button(new Rect(10, 10, 150, 100), "test"))
        {
            _runTutorial();
        }
    }*/

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
	_tutorialPanel.SetActive(_toRunStatsTutorial);
    }

    void _setRunStatsTutorial(bool val)
    {
	_toRunStatsTutorial = val;
    }
}
