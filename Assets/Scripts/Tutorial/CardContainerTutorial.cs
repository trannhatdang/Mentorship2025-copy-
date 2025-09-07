using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
public class CardContainerTutorial : CardContainer
{
	protected override void Awake()
	{
		RectTransform[] templist = GetComponentsInChildren<RectTransform>(true);

		foreach (var rect in templist)
		{
			if (rect.parent.parent == this.gameObject.transform)
			{
				_cardSlots.Add(rect);
			}
		}

		_onPlayerBeginTurn.EventChannel += OnPlayerBeginTurn;
		foreach (var card in _combatCardDeckSO.GetCombatCards())
		{
			GameObject cardInstance = Instantiate(card.gameObject, _fadeImage.rectTransform);
			cardInstance.SetActive(false);
			var newCard = cardInstance.GetComponent<CardBase>();
			newCard.SetCardContainer(this);
			_cardsInDeck.Add(newCard);
		}
	}
	protected override void OnPlayerBeginTurn()
	{
		for(int i = 0; i < 4; ++i)
		{
			DrawCard();
		}
	}
}
