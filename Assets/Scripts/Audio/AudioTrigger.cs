using UnityEngine;

public class AudioTrigger : MonoBehaviour
{
    public static AudioTrigger Instance { get; private set; }
    [SerializeField] private AudioClipSO _neutralBgMusic;
    [SerializeField] private AudioClipSO _joyBgMusic;
    [SerializeField] private AudioClipSO _sorrowBgMusic;
    [SerializeField] private AudioClipSO _angerBgMusic;
    [SerializeField] private AudioClipSO _fearBgMusic;
    private AudioClipSO _audioClipSO;
    [SerializeField] private PlayAudioEventSO _playAudioEventSO;
    public bool triggerOnStart = false, triggerOnEnable = false, triggerOnDisable = false, triggerOnDestroy = false;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
    private void Start()
    {
        if (triggerOnStart)
        {
            _audioClipSO = _neutralBgMusic; // Temp bg music is Anger
            _playAudioEventSO.RaiseEvent(_audioClipSO);
        }
    }
    private void OnEnable()
    {
        if (triggerOnEnable)
        {
            _playAudioEventSO.RaiseEvent(_audioClipSO);
        }
    }
    private void OnDisable()
    {
        if (triggerOnDisable)
        {
            _playAudioEventSO.RaiseEvent(_audioClipSO);
        }
    }
    private void OnDestroy()
    {
        if (triggerOnDestroy)
        {
            _playAudioEventSO.RaiseEvent(_audioClipSO);
        }
    }

    // Used by buttons.
    public void TriggerAudio(EmotionState emotionState)
    {
        switch (emotionState)
        {
            case EmotionState.Neutral:
                _audioClipSO = _neutralBgMusic;
                break;
            case EmotionState.Joy:
                _audioClipSO = _joyBgMusic;
                break;
            case EmotionState.Sorrow:
                _audioClipSO = _sorrowBgMusic;
                break;
            case EmotionState.Anger:
                _audioClipSO = _angerBgMusic;
                break;
            case EmotionState.Fear:
                _audioClipSO = _fearBgMusic;
                break;
        }
        _playAudioEventSO.RaiseEvent(_audioClipSO);
    }
}
