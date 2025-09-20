using UnityEngine;

[CreateAssetMenu(fileName = "ActiveMenuDeckSO", menuName = "Card/ActiveMenuDeckSO")]
public class ActiveMenuDeckSO : ActiveCardDeckSO
{
	[SerializeField] ActiveCardDeckSO _activeCardDeck;
	[SerializeField] StringEventChannelSO _noticeChannel;

	public bool ConfirmDeck()
	{
		CardBase cardThatIsTooMuch = _activeCardDeck.HasTooManyCards();
		if(_activeCardDeck.HasInvalidCards())
		{
			_noticeChannel.RaiseEvent("Deck has cards you dont have yet!");
			return false;
		}
		else if(cardThatIsTooMuch)
		{
			_noticeChannel.RaiseEvent("Deck has too many copies of " + cardThatIsTooMuch.GetCardInfo().cardName);
			return false;
		}
		else if(_activeCardDeck.Count() < CombatCardDeckSO.MinCardsInDeck)
		{
			_noticeChannel.RaiseEvent("Deck not enough cards!");
			return false;
		}
		_noticeChannel.RaiseEvent("Deck saved!");
		_activeCardDeck.SetRefDeck(this.ReferenceDeck);
		return true;
	}
}
