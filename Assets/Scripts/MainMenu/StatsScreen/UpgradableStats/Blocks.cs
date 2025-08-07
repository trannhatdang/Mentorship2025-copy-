using UnityEngine;
using UnityEngine.UI;

public class Blocks : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is create
    [SerializeField] GameObject _on;

    public void TurnOn()
    {
	_on.SetActive(true);
    }
}
