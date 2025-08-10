using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneHandler : MonoBehaviour
{
    private SceneLoadBase _sceneLoader;
    [SerializeField] private Camera _cam;
    private AudioListener _audioListener;

    public static string SceneLoaderPath = "SceneLoader";
    private static int _nextSceneIndex = 0;
    private static int _prevSceneIndex = 0;
    private static bool _lock = false;

    private void Awake()
    {
        _sceneLoader = transform.GetChild(0).GetComponent<SceneLoadBase>();
        _audioListener = _cam.GetComponent<AudioListener>();
        
        if (_audioListener != null)
        {
            _audioListener.enabled = false;
        }

        _sceneLoader.InitLoader();
        _cam.gameObject.SetActive(false); 
    }

    // Used this method to load sceneLoader, then the start method will load next scene.
    public static void LoadSceneByIndex(int index)
    {
        if (_lock) return;
        _prevSceneIndex = SceneManager.GetActiveScene().buildIndex;
        _nextSceneIndex = index;
        SceneManager.LoadScene(SceneLoaderPath, LoadSceneMode.Additive);
    }

    public static void LoadNextScene()
    {
        if (_lock) return;
        _prevSceneIndex = SceneManager.GetActiveScene().buildIndex;
        _nextSceneIndex = _prevSceneIndex + 1; 
        SceneManager.LoadScene(SceneLoaderPath, LoadSceneMode.Additive);
    }

    private async void Start()
    {
        // Don't let this object be destroyed when the original scene is unloaded
        // DontDestroyOnLoad(this.gameObject.transform.root.gameObject);
        await HelpLoadingScene();
    }

    private async UniTask HelpLoadingScene()
    {
        try
        {
            _lock = true;

            // Activate our camera for the loading effect
            _cam.gameObject.SetActive(true); 

            // Start loading effect.
            _sceneLoader.StartLoading();
            await UniTask.Delay(TimeSpan.FromSeconds(_sceneLoader.GetEffectTime()), cancellationToken: this.GetCancellationTokenOnDestroy());
            await UniTask.Delay(500);
            // Unload previous scene.
            await SceneManager.UnloadSceneAsync(_prevSceneIndex);

            // NOW it is safe to enable our audio listener, as it's the only one.
            if (_audioListener != null) _audioListener.enabled = true;

            // Load new scene with LoadSceneMode.Additive
            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(_nextSceneIndex, LoadSceneMode.Additive);

            // Handle loading effect.
            await GetProgressEffect(loadOperation);

            // Wait for the new scene to fully initialized.
            await UniTask.WaitUntil(() => loadOperation.isDone);
            
            // Set the new scene active BEFORE we do anything else
            Scene nextScene = SceneManager.GetSceneByBuildIndex(_nextSceneIndex);
            if (nextScene.IsValid() && nextScene.isLoaded)
            {
                SceneManager.SetActiveScene(nextScene);
            }
            
            // The new scene is active, its listener is now the main one. Disable ours.
            if (_audioListener != null) _audioListener.enabled = false;
            
            // Deactivate our camera before the final fade out
            _cam.gameObject.SetActive(false); 

            // Get end loading effect.
            _sceneLoader.EndLoading();

            // Wait to unload sceneLoader.
            await UniTask.Delay(TimeSpan.FromSeconds(_sceneLoader.GetEffectTime()), cancellationToken: this.GetCancellationTokenOnDestroy());

            // Unload this loader scene. Using Destroy is safer with DontDestroyOnLoad
            // await SceneManager.UnloadSceneAsync(SceneLoaderPath); 
            Destroy(this.gameObject.transform.root.gameObject);

            _lock = false;
        }
        catch (OperationCanceledException)
        {
            Debug.Log("Scene loading was cancelled.");
            _lock = false;
            // Ensure we clean up if cancelled
            Destroy(this.gameObject.transform.root.gameObject);
        }
    }

    private async UniTask GetProgressEffect(AsyncOperation asyncOperation)
    {
        // This part is fine, no changes needed
        asyncOperation.allowSceneActivation = false;
        float stallTime = 0.9f;
        while (asyncOperation.progress < stallTime)
        {
            float progress = Mathf.Clamp01(asyncOperation.progress / stallTime);
            Debug.Log($"Progress {progress}");
            await UniTask.Yield();
        }
        asyncOperation.allowSceneActivation = true;
    }
}