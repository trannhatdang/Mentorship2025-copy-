using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class FirstSceneRandomImg : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] List<Sprite> _sprites;
    void Awake()
    {
	int rand = Random.Range(0, _sprites.Count-1);
	Debug.Log(rand);
	GetComponent<Image>().sprite = _sprites[rand];
    }
}
