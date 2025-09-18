using UnityEngine;
using UnityEngine.Video;
[RequireComponent(typeof(VideoPlayer))]
public class VidPlayer : MonoBehaviour
{
    private VideoPlayer _vid;
    [SerializeField] private string _vidFileName;
    private string _url;
    private void Awake()
    {
        _vid = GetComponent<VideoPlayer>();
        _url = System.IO.Path.Combine(Application.streamingAssetsPath, _vidFileName);
    }
    private void OnEnable() {
        PlayVideo();
    }
    public void PlayVideo()
    {
        _vid.url = _url;
        _vid.Play();
    }
}
