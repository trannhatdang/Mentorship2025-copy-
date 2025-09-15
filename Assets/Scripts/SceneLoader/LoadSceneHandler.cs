using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneHandler : MonoBehaviour
{
    private SceneLoadBase _sceneLoader;
    [SerializeField] private Camera _cam;
    public static string SceneLoaderPath = "SceneLoader";
    private static int _nextSceneIndex = 0;
    private static int _prevSceneIndex = 0;
    private static bool _lock = false;

    private void Awake()
    {
        _sceneLoader = transform.GetChild(0).GetComponent<SceneLoadBase>();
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
        _prevSceneIndex = _nextSceneIndex++;
        SceneManager.LoadScene(SceneLoaderPath, LoadSceneMode.Additive);
    }

    private async void Start()
    {
        await HelpLoadingScene();
    }
    private async UniTask HelpLoadingScene()
    {
        // Use a try-finally block to guarantee the lock is released.
        try
        {
            _lock = true;

            // Ensure the SceneLoader's own components have a frame to initialize.
            // await UniTask.Yield(PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy());
            
            // 1. Start loading effect (e.g., fade to black).
            _sceneLoader.StartLoading();
            

            // Wait for the intro effect to finish before proceeding.
            // await UniTask.Delay(TimeSpan.FromSeconds(_sceneLoader.GetEffectTime()), cancellationToken: this.GetCancellationTokenOnDestroy());
            await UniTask.Delay(1000, cancellationToken: this.GetCancellationTokenOnDestroy());
           _cam.gameObject.SetActive(true);
            await SceneManager.UnloadSceneAsync(_prevSceneIndex);
            
            // IMPORTANT.
            await UniTask.Delay(200);
            ////////////
        

            // --- REVISED LOADING LOGIC ---

            // 2. Start loading the new scene in the background, but don't activate it.
            // It will pause at 90% completion.
            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(_nextSceneIndex, LoadSceneMode.Additive);
            // loadOperation.allowSceneActivation = false;

            // Wait until the scene is loaded and ready for activation.
            // while (loadOperation.progress < 0.9f)
            // {
            //     // You can update a loading progress bar here using loadOperation.progress
            //     await UniTask.Yield(cancellationToken: this.GetCancellationTokenOnDestroy());
            // }

            // 3. The new scene is ready. Now, unload the old scene.
            

            // 4. Activate the new scene. This will be very fast.
            // loadOperation.allowSceneActivation = true;
            // Wait for the scene activation to fully complete.
            await UniTask.WaitUntil(() => loadOperation.isDone, cancellationToken: this.GetCancellationTokenOnDestroy());

            // 5. Set the new scene as the active scene.
            Scene nextScene = SceneManager.GetSceneByBuildIndex(_nextSceneIndex);
            if (nextScene.IsValid())
            {
                
                SceneManager.SetActiveScene(nextScene);
            }
            else
            {
                Debug.LogWarning($"Failed to set scene with build index {_nextSceneIndex} as active.");
            }

            _cam.gameObject.SetActive(false);

            // 6. Get end loading effect (e.g., fade from black).
            _sceneLoader.EndLoading();
            // await UniTask.Delay(TimeSpan.FromSeconds(_sceneLoader.GetEffectTime()), cancellationToken: this.GetCancellationTokenOnDestroy());
            await UniTask.Delay(1000, cancellationToken: this.GetCancellationTokenOnDestroy());

            

            // 7. Unload this SceneLoader scene.
            await SceneManager.UnloadSceneAsync(SceneLoaderPath);
        }
        catch (OperationCanceledException)
        {
            Debug.Log("Scene loading was canceled because the loader object was destroyed.");
        }
        catch (Exception ex)
        {
            Debug.LogError($"An error occurred during scene loading: {ex}");
        }
        finally
        {
            _lock = false;
        }
    }

    private async UniTask GetProgressEffect(AsyncOperation asyncOperation)
    {
        // asyncOperation.allowSceneActivation = false;

        float stallTime = 0.9f;

        /*
        - Wait to load next scene asynchronously.
        - When allowSceneActivation = false -> loadOperation.progress will not exceed 0.9(= stallTime).
        - Can have some progress UI effects in here.
        */
        while (asyncOperation.progress < stallTime)
        {
            // Add some progress UI like progress slider.
            float progress = Mathf.Clamp01(asyncOperation.progress / stallTime);
            // Debug.Log($"Progress {progress}");
            await UniTask.Yield(); // prevent main thread blocking.
        }

        // asyncOperation.allowSceneActivation = true;
    }
}
