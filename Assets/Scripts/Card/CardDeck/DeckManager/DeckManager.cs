using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public interface IDeckManager
{
	public List<CardBase> Search(string input);
	public List<CardBase> GetDeck();
	public int GetMaxNumCardsInDeck();
	public int GetMaxCardDupe();
	public int GetCardCount(CardBase _card);
	public bool AddCard(CardBase _card);
	public bool RemoveCard(CardBase _card);
}
