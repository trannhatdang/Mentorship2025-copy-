using UnityEngine;

[CreateAssetMenu(fileName = "ActiveMenuDeckSO", menuName = "Card/ActiveMenuDeckSO")]
public class ActiveMenuDeckSO : ActiveCardDeckSO
{
	[SerializeField] ActiveCardDeckSO _activeMenuDeck;

	public void ConfirmDeck()
	{
		_activeMenuDeck.SetRefDeck(this._refDeck);
	}
	

}
