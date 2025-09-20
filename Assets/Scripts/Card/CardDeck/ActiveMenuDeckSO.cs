using UnityEngine;

[CreateAssetMenu(fileName = "ActiveMenuDeckSO", menuName = "Card/ActiveMenuDeckSO")]
public class ActiveMenuDeckSO : ActiveCardDeckSO
{
	[SerializeField] ActiveCardDeckSO _activeCardDeck;
	[SerializeField] StringEventChannelSO _noticeChannel;

	public bool ConfirmDeck()
	{
		if(_activeCardDeck.ReferenceDeck.Count() < CombatCardDeckSO.MinCardsInDeck)
		{
			_noticeChannel.RaiseEvent("Deck not enough cards!");
			return false;
		}
		_activeCardDeck.SetRefDeck(this.ReferenceDeck);
		return true;
	}
	

}
