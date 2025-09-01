using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class CardContainer : MonoBehaviour
{
    [Header("User Card Management")]
    [SerializeField] private VoidEventChannelSO _onPlayerBeginTurn;
    [SerializeField] private CombatCardDeckSO _combatCardDeckSO;
    [SerializeField] private Image _fadeImage;
    [SerializeField] private List<RectTransform> _cardSlots = new List<RectTransform>();
    private int _maxActiveCards = 4; // Maximum number of cards that can be active at once
    private int _duplicateCardLimit = 4;

    // Contains all cards which can be drawn (including duplicates).
    [SerializeField]private List<CardBase> _userCards = new List<CardBase>();

    // Currently active cards in hand.
    private List<CardBase> _currentActiveCards = new List<CardBase>();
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
    }
    private RectTransform GetNewSlot()
    {
        foreach (var slot in _cardSlots)
        {
            if (!slot.gameObject.activeSelf) return slot;
        }
        return null;
    }
    public void ActiveCardsInHand(bool val = true)
    {
        if (val)
        {
            for (int i = 0; i < _currentActiveCards.Count; i++)
            {
                _currentActiveCards[i].SetCardSlot(GetNewSlot());
                _currentActiveCards[i].gameObject.SetActive(true);
            }
            _fadeImage.gameObject.SetActive(true);
        }
        else
        {
            _fadeImage.gameObject.SetActive(false);
        }
    }

    public void DrawCard()
    {
        if (_currentActiveCards.Count >= _maxActiveCards) return;

        var newCard = _userCards[0];
        _currentActiveCards.Add(newCard);
        _userCards.RemoveAt(0);
        newCard.SetCardSlot(GetNewSlot());
        newCard.gameObject.SetActive(true);

    }
}
