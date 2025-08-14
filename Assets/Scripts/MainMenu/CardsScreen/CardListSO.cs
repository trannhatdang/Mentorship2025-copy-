using UnityEngine;
using System.Collections.Generic;
using System.Linq;

[CreateAssetMenu(fileName="CardListSO", menuName="MainMenu/Cards/CardListSO")]
public class CardsListSO : ScriptableObject
{
	[SerializeField] List<CardInfoSO> _cardsInfo = new List<CardInfoSO>();

	public List<CardInfoSO> GetCards()
	{
		return _cardsInfo;
	}
}
