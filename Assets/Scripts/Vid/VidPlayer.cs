using UnityEngine;
using UnityEngine.Video;
[RequireComponent(typeof(VideoPlayer))]
public class VidPlayer : MonoBehaviour
{
    private VideoPlayer _vid;
    [SerializeField] private string _vidFileName;
    private void Awake()
    {
        _vid = GetComponent<VideoPlayer>();
    }
    private void OnEnable() {
        PlayVideo();
    }
    public void PlayVideo()
    {
        string url = System.IO.Path.Combine(Application.streamingAssetsPath, _vidFileName);
        _vid.url = url;
        _vid.Play();
    }
}
