using System.Collections.Generic;
using CustomObjectPool;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
public class CardContainer : MonoBehaviour
{
    [Header("User Card Management")]
    [SerializeField] protected VoidEventChannelSO _onPlayerBeginTurn;
    [SerializeField] protected VoidEventChannelSO _onPlayerEndTurn;
    [SerializeField] protected CombatCardDeckSO _combatCardDeckSO;
    [SerializeField] protected Image _fadeImage;
    [SerializeField] protected List<RectTransform> _cardSlots = new List<RectTransform>();

    [SerializeField] protected FPInforSO _fpInforSO;
    [Header("Discard Pile & Deck")]
    [SerializeField] protected DiscardPile _discardPile;
    [SerializeField] protected Deck _deck;
    protected int _fpDrawCost = 1; // FP cost to draw a card
    protected int _maxActiveCards = 4; // Maximum number of cards that can be active at once

    // Contains all cards which can be drawn (including duplicates).
    protected List<CardBase> _cardsInDeck = new List<CardBase>();

    // Currently active cards in hand.
    protected List<CardBase> _cardsInHand = new List<CardBase>();
    public List<CardBase> RemainingCardsInDeck
    {
	    get
	    {
		List<CardBase> ans = _cardsInDeck;

		ans.Sort(delegate(CardBase x, CardBase y)
			{
				int xFP = x.GetCardInfo().fpCost;
				int yFP = y.GetCardInfo().fpCost;
				if(xFP > yFP)
				{
					return -1;
				}
				else if(xFP == yFP)
				{
					return 0;
				}
				else 
				{
					return 1;
				}
		});

		return ans;
	    }
	    set 
	    {;}
    }
    public bool CanDrawCard { get; set; } = true;
    protected virtual void Awake()
    {
        _onPlayerBeginTurn.EventChannel += OnPlayerBeginTurn;
	_onPlayerEndTurn.EventChannel += OnPlayerEndTurn;
        InitDeck();
        ShuffleCardsInDeck();
	InitHandCards();
        UpdateCardUIEvent.UpdateMaxNum(_maxActiveCards);
    }
    protected virtual void Start()
    {
        UpdateCardUIEvent.UpdateCurNum(_cardsInHand.Count);
    }
    private void OnDestroy()
    {
        _onPlayerBeginTurn.EventChannel -= OnPlayerBeginTurn;
	_onPlayerEndTurn.EventChannel -= OnPlayerEndTurn;
    }

    protected virtual void OnPlayerBeginTurn()
    {
	for(int i = 0; i < 4; ++i)
	{
		DrawCard();
	}
    }

    protected virtual void OnPlayerEndTurn()
    {
	RemoveAllCardsFromHand();
    }

    private void ShuffleCardsInDeck()
    {
        for (int i = 0; i < _cardsInDeck.Count; i++)
        {
            CardBase temp = _cardsInDeck[i];
            int randomIndex = Random.Range(0, _cardsInDeck.Count);
            _cardsInDeck[i] = _cardsInDeck[randomIndex];
            _cardsInDeck[randomIndex] = temp;
        }
    }

    protected void InitHandCards()
    {
        for (int i = 0; i < _maxActiveCards; i++)
        {
            _cardsInHand.Add(_cardsInDeck[0]);
            _cardsInDeck.RemoveAt(0);
        }

        for (int i = 0; i < _cardsInHand.Count; i++)
        {
            _cardsInHand[i].SetCardSlot(GetNewSlot());
            _cardsInHand[i].AlignToSlot();
        }
    }
    private RectTransform GetNewSlot()
    {
        foreach (var slot in _cardSlots)
        {
            if (!slot.gameObject.activeSelf)
            {
                slot.gameObject.SetActive(true);
                return slot;
            }
        }
        return null;
    }

    public void ActivateCardsInHand(bool val = true)
    {
        if (val)
        {
            for (int i = 0; i < _cardsInHand.Count; i++)
            {
                // _cardsInHand[i].SetCardSlot(GetNewSlot());
                _cardsInHand[i].AlignToSlot();
                _cardsInHand[i].gameObject.SetActive(true);
            }
            _fadeImage.gameObject.SetActive(true);
            _fadeImage.raycastTarget = false;
        }
        else
        {
            _fadeImage.gameObject.SetActive(false);
        }
    }

    public virtual void DrawCard()
    {
        if (_fpInforSO.currentFP < _fpDrawCost)
        {
            ObjectPoolManager.GetPoolingObject<NotiPopup>()?.DisplayNoti("Not enough FP to draw a card!");
            return;
        }
        if (!CanDrawCard || _cardsInHand.Count >= _maxActiveCards) return;
        if (_cardsInDeck.Count == 0)
        {
		ShuffleDiscardPileBackToDeck();
        }

        CanDrawCard = false;
        //_fpInforSO.OnChangeFPEvent(-_fpDrawCost);
        var newCard = _cardsInDeck[0];
        _cardsInHand.Add(newCard);
        _cardsInDeck.RemoveAt(0);
        newCard.SetCardSlot(GetNewSlot());
        newCard.gameObject.SetActive(true);
        UpdateCardUIEvent.UpdateCurNum(_cardsInHand.Count);
        CanDrawCard = true;
	ActivateCardsInHand(true);
    }

    public void RemoveCardFromHand(CardBase card)
    {
        if (_cardsInHand.Contains(card))
        {
            // Inactive the last slot.
            _cardSlots[_cardsInHand.Count - 1].gameObject.SetActive(false);

            // Remove the card from current active cards in hand.
            _cardsInHand.Remove(card);
	    _discardPile.Add(card);

            // Realign the remaining cards.
            for (int i = 0; i < _cardsInHand.Count; i++)
            {
                if (_cardSlots[i].gameObject.activeSelf)
                {
                    _cardsInHand[i].SetCardSlot(_cardSlots[i]);
                }
            }
        }
    }

    void RemoveAllCardsFromHand()
    {
	RectTransform discardRect = _discardPile.gameObject.transform as RectTransform;
	foreach(CardBase card in _cardsInHand)
	{
		RemoveCardFromHand(card);
		card.SetCardSlot(discardRect);
		card.AlignToSlot();
	}
    }

    void InitDeck()
    {
	List<CardBase> _combatCards = _combatCardDeckSO.GetCombatCards();

        foreach (var card in _combatCards)
        {
            GameObject cardInstance = Instantiate(card.gameObject, _fadeImage.rectTransform);
            cardInstance.SetActive(false);
            var newCard = cardInstance.GetComponent<CardBase>();
            newCard.SetCardContainer(this);
            _cardsInDeck.Add(newCard);
        }
    }

    void ShuffleDiscardPileBackToDeck()
    {
	List<CardBase> _discardList = _discardPile.CardList;
	foreach(var card in _discardList)
	{
		_cardsInDeck.Add(card);
	}
	_discardPile.Clear();
	ShuffleCardsInDeck();

	RectTransform rect = _deck.gameObject.transform as RectTransform;

	foreach(var card in _cardsInDeck)
	{	
		(card.gameObject.transform as RectTransform).scale = .2f;
		card.gameObject.SetActive(true);
		card.SetCardSlot(rect);
		card.AlignToSlot(false, true);
	}
    }
}
