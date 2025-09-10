using UnityEngine;
using TMPro;

public class DeckCardAmount : MonoBehaviour
{
	[SerializeField] VoidEventChannelSO _onChangeCardsInDeck;
	private TMP_Text _tmpText;

	void OnEnable()
	{
		_onChangeCardsInDeck.EventChannel += changeText;
	}
	void OnDisable()
	{
		_onChangeCardsInDeck.EventChannel -= changeText;
	}
	void Start()
	{
		_tmpText = GetComponent<TMP_Text>();
	}

	void changeText()
	{
	}


}
