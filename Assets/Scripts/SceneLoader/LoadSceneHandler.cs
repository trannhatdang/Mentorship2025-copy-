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
        // _cam.gameObject.SetActive(false);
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

            // --- Improvement 2: Wait for one frame to ensure all components initialize ---
            // This is crucial for builds to prevent race conditions with UI animations.
            await UniTask.Yield(PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy());

            // Start loading effect (e.g., fade to black).
            _sceneLoader.StartLoading();
            await UniTask.Delay((int)(_sceneLoader.GetEffectTime() * 1000f), cancellationToken: this.GetCancellationTokenOnDestroy());

            // --- Improvement 1: Changed Loading Order ---
            await SceneManager.UnloadSceneAsync(_prevSceneIndex);
            await UniTask.Delay(200);
            // 1. Start loading the new scene in the background. It will pause at 90%
            AsyncOperation loadOperation = SceneManager.LoadSceneAsync(_nextSceneIndex, LoadSceneMode.Additive);
            loadOperation.allowSceneActivation = false;

            await GetProgressEffect(loadOperation);

            // (Optional) You can still have a progress bar here while the old scene is visible under the fade.
            // await GetProgressEffect(loadOperation); // This can be simplified or removed if not needed.
            while (loadOperation.progress < 0.9f)
            {
                // You can update a loading bar UI here.
                await UniTask.Yield(cancellationToken: this.GetCancellationTokenOnDestroy());
            }

            // 2. Now that the new scene is ready to activate, unload the old scene.
            // We activate our temporary camera to ensure something is rendering the fade screen.
            // _cam.gameObject.SetActive(true);
            // await SceneManager.UnloadSceneAsync(_prevSceneIndex);

            // 3. Activate the new scene. This will happen very quickly.
            loadOperation.allowSceneActivation = true;
            await loadOperation; // Wait for the scene activation to complete

            // 4. Set the new scene as the active one.
            Scene nextScene = SceneManager.GetSceneByBuildIndex(_nextSceneIndex);
            if (nextScene.IsValid() && nextScene.isLoaded)
            {
                SceneManager.SetActiveScene(nextScene);
            }

            // The new scene's camera is now active. We can disable ours.
            // _cam.gameObject.SetActive(false);

            // Get end loading effect (e.g., fade from black).
            _sceneLoader.EndLoading();
            await UniTask.Delay((int)(_sceneLoader.GetEffectTime() * 1000f), cancellationToken: this.GetCancellationTokenOnDestroy());

            // 5. Unload this SceneLoader scene.
            await SceneManager.UnloadSceneAsync(SceneLoaderPath);
        }
        catch (OperationCanceledException)
        {
            // This is expected if the object is destroyed during the async operation.
            Debug.Log("Scene loading was canceled.");
        }
        catch (Exception ex)
        {
            // Catch any other unexpected errors.
            Debug.LogError($"An error occurred during scene loading: {ex}");
        }
        finally
        {
            // Guarantee the lock is always released.
            _lock = false;
        }
    }

    private async UniTask GetProgressEffect(AsyncOperation asyncOperation)
    {
        asyncOperation.allowSceneActivation = false;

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
            Debug.Log($"Progress {progress}");
            await UniTask.Yield(); // prevent main thread blocking.
        }

        asyncOperation.allowSceneActivation = true;
    }
}