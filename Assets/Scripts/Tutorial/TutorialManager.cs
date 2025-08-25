using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] GameObject _tutorialPanel;

    void OnGUI()
    {
        if(GUI.Button(new Rect(10, 10, 150, 100), "test"))
        {
            _runTutorial();
        }
    }

    void _runTutorial()
    {
        _tutorialPanel.SetActive(true);
    }
}