using System.Collections.Generic;
using CustomObjectPool;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
public class CardContainer : MonoBehaviour
{
    [Header("User Card Management")]
    [SerializeField] protected VoidEventChannelSO _onPlayerBeginTurn;
    [SerializeField] protected CombatCardDeckSO _combatCardDeckSO;
    [SerializeField] protected Image _fadeImage;
    [SerializeField] protected List<RectTransform> _cardSlots = new List<RectTransform>();

    [SerializeField] protected FPInforSO _fpInforSO;
    protected int _fpDrawCost = 1; // FP cost to draw a card
    protected int _maxActiveCards = 4; // Maximum number of cards that can be active at once

    // Contains all cards which can be drawn (including duplicates).
    [SerializeField] protected List<CardBase> _userCards = new List<CardBase>();

    // Currently active cards in hand.
    protected List<CardBase> _currentActiveCards = new List<CardBase>();
    public bool CanDrawCard { get; set; } = true;
    protected virtual void Awake()
    {
        _onPlayerBeginTurn.EventChannel += OnPlayerBeginTurn;
        InitUserCards();
        ShuffleCardsInList();
        InitCurCards();
        UpdateCardUIEvent.UpdateMaxNum(_maxActiveCards);
    }
    protected virtual void Start()
    {
        UpdateCardUIEvent.UpdateCurNum(_currentActiveCards.Count);
    }
    private void OnDestroy()
    {
        _onPlayerBeginTurn.EventChannel -= OnPlayerBeginTurn;
    }

    protected virtual void OnPlayerBeginTurn()
    {
        // DrawCard();
    }
    
    private void ShuffleCardsInList()
    {
        for (int i = 0; i < _userCards.Count; i++)
        {
            CardBase temp = _userCards[i];
            int randomIndex = Random.Range(0, _userCards.Count);
            _userCards[i] = _userCards[randomIndex];
            _userCards[randomIndex] = temp;
        }
    }

    protected void InitCurCards()
    {
        for (int i = 0; i < _maxActiveCards; i++)
        {
            _currentActiveCards.Add(_userCards[0]);
            _userCards.RemoveAt(0);
        }
        for (int i = 0; i < _currentActiveCards.Count; i++)
        {
            _currentActiveCards[i].SetCardSlot(GetNewSlot());
            _currentActiveCards[i].AlignToSlot();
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
    public void ActiveCardsInHand(bool val = true)
    {
        if (val)
        {
            for (int i = 0; i < _currentActiveCards.Count; i++)
            {
                // _currentActiveCards[i].SetCardSlot(GetNewSlot());
                _currentActiveCards[i].AlignToSlot();
                _currentActiveCards[i].gameObject.SetActive(true);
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
        if (!CanDrawCard || _currentActiveCards.Count >= _maxActiveCards) return;
        if (_userCards.Count == 0)
        {
            InitUserCards();
        }
        CanDrawCard = false;
        _fpInforSO.OnChangeFPEvent(-_fpDrawCost);
        var newCard = _userCards[0];
        _currentActiveCards.Add(newCard);
        _userCards.RemoveAt(0);
        newCard.SetCardSlot(GetNewSlot());
        newCard.gameObject.SetActive(true);
        UpdateCardUIEvent.UpdateCurNum(_currentActiveCards.Count);
        CanDrawCard = true;
    }

    public void RemoveCardFromHand(CardBase card)
    {
        if (_currentActiveCards.Contains(card))
        {
            // Inactive the last slot.
            _cardSlots[_currentActiveCards.Count - 1].gameObject.SetActive(false);

            // Remove the card from current active cards in hand.
            _currentActiveCards.Remove(card);

            // Realign the remaining cards.
            for (int i = 0; i < _currentActiveCards.Count; i++)
            {
                if (_cardSlots[i].gameObject.activeSelf)
                {
                    _currentActiveCards[i].SetCardSlot(_cardSlots[i]);
                }
            }
        }
    }

    void InitUserCards()
    {
        foreach (var card in _combatCardDeckSO.GetCombatCards())
        {
            GameObject cardInstance = Instantiate(card.gameObject, _fadeImage.rectTransform);
            cardInstance.SetActive(false);
            var newCard = cardInstance.GetComponent<CardBase>();
            newCard.SetCardContainer(this);
            _userCards.Add(newCard);
        }
    }


}
