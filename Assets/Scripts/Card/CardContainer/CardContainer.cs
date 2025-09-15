using System;
using System.Collections.Generic;
using CustomObjectPool;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using DG.Tweening;
using Cysharp.Threading.Tasks;
using UnityEngine.EventSystems;
public class CardContainer : MonoBehaviour
{
    [Header("User Card Management")]
    [SerializeField] protected Image _fadeImage;
    [SerializeField] protected List<RectTransform> _cardSlots = new List<RectTransform>();
    [SerializeField] protected List<CardBase> _cardsInDeck = new List<CardBase>();
    [SerializeField] protected List<CardBase> _cardsInHand = new List<CardBase>();
    [SerializeField] protected FPInforSO _fpInforSO;

    [Header("Discard Pile & Deck")]
    [SerializeField] protected InGameDeck _inGameDeck;
    [SerializeField] protected DiscardPileUI _discardPile;
    [SerializeField] protected CombatCardDeckSO _activeDeck;

    [Header("Event Channels")]
    [SerializeField] protected VoidEventChannelSO _onPlayerBeginTurn;
    [SerializeField] protected VoidEventChannelSO _onPlayerEndTurn;

    protected int _fpDrawCost = 1; // FP cost to draw a card
    protected int _maxActiveCards = 4; // Maximum number of cards that can be active at once
    public List<CardBase> RemainingCardsInDeck
    {
        get
        {
            List<CardBase> ans = new List<CardBase>();

            foreach (var card in _cardsInDeck)
            {
                ans.Add(card);
            }

            ans.Sort(delegate (CardBase x, CardBase y)
                {
                    int xFP = (int)x.GetCardInfo().emotionChange;
                    int yFP = (int)y.GetCardInfo().emotionChange;
                    if (xFP > yFP)
                    {
                        return -1;
                    }
                    else if (xFP == yFP)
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
        private set
        {; }
    }
    public bool CanDrawCard { get; set; } = true;
    void OnEnable()
    {
        _onPlayerBeginTurn.EventChannel += OnPlayerBeginTurn;
        _onPlayerEndTurn.EventChannel += OnPlayerEndTurn;
    }
    void OnDisable()
    {
        _onPlayerBeginTurn.EventChannel -= OnPlayerBeginTurn;
        _onPlayerEndTurn.EventChannel -= OnPlayerEndTurn;
    }
    protected virtual void Awake()
    {
        InitDeck();
        ShuffleCardsInDeck();
        InitHandCards();
        UpdateCardUIEvent.UpdateMaxNum(_maxActiveCards);
    }
    protected virtual void Start()
    {
        UpdateCardUIEvent.UpdateCurNum(_cardsInHand.Count);
    }

    protected virtual async void OnPlayerBeginTurn()
    {
        ActivateCardsInHand(true);
        await DrawCard();
    }

    protected virtual void OnPlayerEndTurn()
    {
    }

    private void ShuffleCardsInDeck()
    {
        for (int i = 0; i < _cardsInDeck.Count; i++)
        {
            CardBase temp = _cardsInDeck[i];
            int randomIndex = UnityEngine.Random.Range(0, _cardsInDeck.Count);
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
                _cardsInHand[i].AlignToSlot();
                _cardsInHand[i].gameObject.SetActive(true);
            }
        }
        else
        {
            for (int i = 0; i < _cardsInHand.Count; i++)
            {
                _cardsInHand[i].AlignToSlot();
                _cardsInHand[i].gameObject.SetActive(false);
            }
        }
    }

    public async virtual UniTask DrawCard()
    {
        if (_cardsInDeck.Count == 0)
        {
            await ShuffleDiscardPileBackToDeck();
        }
        /*if (_fpInforSO.currentFP < _fpDrawCost)
            {
                ObjectPoolManager.GetPoolingObject<NotiPopup>()?.DisplayNoti("Not enough FP to draw a card!");
                return;
            }*/
        if (!CanDrawCard || _cardsInHand.Count >= _maxActiveCards) return;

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

    void InitDeck()
    {
        List<CardBase> _combatCards = _activeDeck.GetCombatCards();
        foreach (var card in _combatCards)
        {
            GameObject cardInstance = Instantiate(card.gameObject, _inGameDeck.gameObject.transform);
            cardInstance.SetActive(false);
            var newCard = cardInstance.GetComponent<CardBase>();
            newCard.SetCardContainer(this);
            _cardsInDeck.Add(newCard);
        }
    }

    async UniTask ShuffleDiscardPileBackToDeck()
    {
        List<CardBase> _discardList = _discardPile.GetDiscardedCards();
        RectTransform rect = _inGameDeck.gameObject.transform as RectTransform;
        foreach (var card in _discardList)
        {
            _cardsInDeck.Add(card);
            card.gameObject.SetActive(true);
            card.AlignToDeck(rect);
            await UniTask.Delay(TimeSpan.FromSeconds(.05f), ignoreTimeScale: false);
        }
        await UniTask.Delay(TimeSpan.FromSeconds(.2f), ignoreTimeScale: false);
        _discardPile.Clear();
        ShuffleCardsInDeck();
    }

    public bool AddCardDirectlyToHand(CardBase card)
    {
        if (_cardsInHand.Count >= _maxActiveCards)
        {
            Debug.LogWarning("Hand is full. Cannot add card directly.");
            return false;
        }
        if (_cardsInHand.Contains(card))
        {
            Debug.LogWarning("Card is already in hand.");
            return false;
        }
        // Remove from deck if present
        _cardsInDeck.Remove(card);

        // Add to hand
        _cardsInHand.Add(card);

        // Assign slot and activate
        card.SetCardSlot(GetNewSlot());
        card.gameObject.SetActive(true);
        card.AlignToSlot();

        UpdateCardUIEvent.UpdateCurNum(_cardsInHand.Count);
        ActivateCardsInHand(true);
        return true;
    }
    public async UniTask ClearHandAndRedraw()
    {
        // Move all cards in hand to discard pile (or deck, as your game logic requires)
        foreach (var card in _cardsInHand)
        {
            _cardsInDeck.Add(card);
            card.gameObject.SetActive(false);
            // Set active false to rect transform also
        }
        foreach (var slot in _cardSlots)
        {
            slot.gameObject.SetActive(false);
        }
        _cardsInHand.Clear();
        UpdateCardUIEvent.UpdateCurNum(_cardsInHand.Count);

        // Draw up to max hand size
        for (int i = 0; i < _maxActiveCards; i++)
        {
            CanDrawCard = true;
            await DrawCard();
        }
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
