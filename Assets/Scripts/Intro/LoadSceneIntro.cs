using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneIntro : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] LoadSceneFunc _loadSceneObj;
    void OnEnable()
    {
	_loadSceneObj.LoadNextScene();
    }
}
