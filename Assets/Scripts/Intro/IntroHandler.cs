using UnityEngine;
using UnityEngine.Playables;

public class IntroHandler : MonoBehaviour
{
    // Ref in IntroSpeedupButton.
    [SerializeField] private FloatEventChannelSO _onSpeedupIntroEventSO;
    private PlayableDirector _playableDirector;
    private void Awake()
    {
        _playableDirector = GetComponent<PlayableDirector>();
    }
    private void OnEnable() {
        _onSpeedupIntroEventSO.EventChannel += Speedup;
    }
    private void OnDisable() {
        _onSpeedupIntroEventSO.EventChannel -= Speedup;
    }
    private void Start() {
        Speedup(1f);
    }
    private void Speedup(float speed)
    {
        _playableDirector.playableGraph.GetRootPlayable(0).SetSpeed(speed);
    }
}
