using UnityEngine;
using UnityEngine.UI;

public class PlayerPanelUI : MonoBehaviour
{
	/*[SerializeField] HealthbarUI _healthbar;
	[SerializeField] */ 

	[SerializeField] GameObject _playerIconGB;
	[SerializeField] Sprite _playerIcon;

	void Start()
	{
		if(_playerIcon) _playerIconGB.GetComponent<Image>().sprite = _playerIcon;
	}

	
}
