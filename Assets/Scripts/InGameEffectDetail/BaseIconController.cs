using Unity.VisualScripting;
using UnityEngine;

public abstract class BaseIconController : MonoBehaviour
{
    [Header("Emotion Icon Prefabs")]
    [SerializeField] protected GameObject joyIcon;
    [SerializeField] protected GameObject angerIcon;
    [SerializeField] protected GameObject sorrowIcon;
    [SerializeField] protected GameObject fearIcon;

}
