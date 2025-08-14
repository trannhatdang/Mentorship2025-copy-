using UnityEngine;
using TMPro;

public class NeededPointsStatsScreen : MonoBehaviour
{
	[SerializeField] EmotionPointSO _tempPointSO;
	private TMP_Text _neededPointsText;
	
	void Start()
	{
		_neededPointsText = GetComponent<TMP_Text>();
		ChangeText();
	}

	void OnEnable()
	{
		_tempPointSO.OnChangedValueEvent += ChangeText;
	}

	void OnDisable()
	{
		_tempPointSO.OnChangedValueEvent -= ChangeText;
	}

	void ChangeText()
	{
		_neededPointsText.text = MainMenu.instance.GetNeededPoints().ToString();
	}
}
