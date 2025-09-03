using UnityEngine;
using UnityEngine.UI;

public class TutorialCard : MonoBehaviour
{
	private Button _button;

	void Awake()
	{
		_button = GetComponent<Button>();
		_button.onClick.AddListener(SendCardInterrupt);
	}

	void SendCardInterrupt()
	{
		TutorialManager.instance.SendTNInterrupt(InterruptTN.CARDS);
	}
} 
