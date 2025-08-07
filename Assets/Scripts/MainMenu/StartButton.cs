using UnityEngine;

public class StartButton : MonoBehaviour
{
    // Ref in CharInBed class.
    [SerializeField] private VoidEventChannelSO _onStartButtonMainMenuEventSO;

    // Used thru button.
    public void StartCombatScene()
    {
        _onStartButtonMainMenuEventSO.RaiseEvent();
    }
}
