using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
public class CardContainer : MonoBehaviour
{
    [Header("User Card Management")]
    [SerializeField] protected VoidEventChannelSO _onPlayerBeginTurn;
    [SerializeField] private CombatCardDeckSO _combatCardDeckSO;
    [SerializeField] private Image _fadeImage;
    [SerializeField] private List<RectTransform> _cardSlots = new List<RectTransform>();
    protected int _maxActiveCards = 4; // Maximum number of cards that can be active at once
    private int _duplicateCardLimit = 4; // Used to instantiate card when init.

    // Contains all cards which can be drawn (including duplicates).
    [SerializeField] protected List<CardBase> _userCards = new List<CardBase>();

    // Currently active cards in hand.
    protected List<CardBase> _currentActiveCards = new List<CardBase>();
    public bool CanDrawCard { get; set; } = true;
    private void Awake()
    {
        _onPlayerBeginTurn.EventChannel += OnPlayerBeginTurn;
        foreach (var card in _combatCardDeckSO.GetCombatCards())
        {
            for (int i = 0; i < _duplicateCardLimit; i++)
            {
                GameObject cardInstance = Instantiate(card.gameObject, _fadeImage.rectTransform);
                cardInstance.SetActive(false);
                var newCard = cardInstance.GetComponent<CardBase>();
                newCard.SetCardContainer(this);
                _userCards.Add(newCard);
            }
        }
        ShuffleCardsInList();
        InitCurCards();

    }
    private void OnDestroy()
    {
        _onPlayerBeginTurn.EventChannel -= OnPlayerBeginTurn;
    }

    private void OnPlayerBeginTurn()
    {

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

    private void InitCurCards()
    {
        for (int i = 0; i < _maxActiveCards; i++)
        {
            _currentActiveCards.Add(_userCards[i]);
            _userCards.RemoveAt(i);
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
        if (!CanDrawCard || _currentActiveCards.Count >= _maxActiveCards) return;
        CanDrawCard = false;
        var newCard = _userCards[0];
        _currentActiveCards.Add(newCard);
        _userCards.RemoveAt(0);
        newCard.SetCardSlot(GetNewSlot());
        newCard.gameObject.SetActive(true);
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


}
