/*
CREATED BY: Son
DATE: 2025-07-28
DESCRIPTION: Abstract base class for all card types.
This class contains the card's information and defines the basic structure for card behavior.
It includes a method to handle mouse down events, which applies the card's effect and deactivates the card.
*/
using System;
using CustomObjectPool;
using Cysharp.Threading.Tasks;
using UnityEngine;

public abstract class CardBase : MonoBehaviour
{
    protected CardEffectController _playerCardEffectController;
    protected CardEffectController _enemyCardEffectController;
    [SerializeField] protected AudioClipSO _cardSelectSFX;
    [SerializeField] protected PlayAudioEventSO playAudioEventChannel;
    [SerializeField] protected CardInfoSO cardInfo; // Serialized field for card information

    // Used to get player, enemy.
    [SerializeField] protected PlayableListInforSO playableListInforSO;
    [SerializeField] protected VoidEventChannelSO onUseCardUIEventChannel; // Event channel for card usage

    protected CardUIBase thisCardUI;

    protected RectTransform cardSlot;
    protected CardContainer cardContainer;
    // Constructor to initialize the card with its information
    public CardBase(CardInfoSO cardInfo)
    {
        this.cardInfo = cardInfo;
    }

    protected virtual void Awake()
    {
        thisCardUI = GetComponent<CardUIBase>();
        
    }
    protected virtual void Start()
    {
        _playerCardEffectController = playableListInforSO.player.cardEffectController;
        _enemyCardEffectController = playableListInforSO.enemy.cardEffectController;
    }
    protected virtual void OnEnable()
    {
        onUseCardUIEventChannel.EventChannel += PlayCardSelectSFX;
    }
    protected virtual void OnDisable()
    {
        CardDetailPopupManager.Instance?.HideCardDetail();
        onUseCardUIEventChannel.EventChannel -= PlayCardSelectSFX;
    }
    public void SetCardContainer(CardContainer container)
    {
        cardContainer = container;
    }
    public void SetCardSlot(RectTransform slot)
    {
        cardSlot = slot;
        (transform as RectTransform).position = slot.position;
    }
    public RectTransform GetCardSlot()
    {
        return cardSlot;
    }
    public void PlayCardSelectSFX()
    {
        Debug.Log("play sfx");
        playAudioEventChannel.RaiseEvent(_cardSelectSFX);
    }
    // Abstract method to get the effect of the card
    // This method must be implemented by derived classes to define specific card effects
    public virtual CardInfoSO GetEffect()
    {
        if (_enemyCardEffectController is null || _playerCardEffectController is null)
        {
            Debug.LogError("Enemy or Player Card Effect Controller is not assigned.");
            return null;
        }
        return this.cardInfo;
    }

    // Method to handle mouse down events
    // This method applies the card's effect and deactivates the card
    public void OnMouseDown()
    {
        // Implement the effect logic for BirthdayPresent here
        // Check if the current fp is enough to use this card
        if (playableListInforSO.player.fPInforSO.currentFP < cardInfo.fpCost)
        {
            Debug.LogWarning("Not enough FP to use card.");
            ObjectPoolManager.GetPoolingObject<CombatTextManager>()?.
            // CombatTextManager.Instance?.
            GetCombatTextEffect("NOT ENOUGH FP", (transform as RectTransform).localPosition, isWorldPos: false);
            return; // Not enough FP to apply the effect
        }

        // Deduct the FP cost, both logically and visually
        playableListInforSO.player.fPInforSO.OnChangeFPEvent?.Invoke(-cardInfo.fpCost);
        playableListInforSO.player.fPInforSO.OnEndChangeFPEvent?.Invoke();

        ObjectPoolManager.GetPoolingObject<ClickedCardEffectManager>()?
            .GetClickEffect(transform as RectTransform, () =>
            {
                // After the click effect is done, apply the card effect
                GetEffect();
            });
        
        // await UniTask.Delay(250, cancellationToken: this.GetCancellationTokenOnDestroy());
        if (thisCardUI != null)
        {
            thisCardUI.OnUseCard();
        }
        else
        {
            Debug.LogWarning("CardUIBase component not found on BirthdayPresent card.");
        }
        // Then, destroy the card
        // Destroy(gameObject);
        // Invoke("DeactivateCard", 0.5f); // Delay to allow any animations to complete
        // DeactivateCard(); moved into GetEffect method
    }

    // Method to deactivate the card
    private async void DeactivateCard()
    {
        await UniTask.Delay(500); // Wait for 0.5 seconds before deactivating
        // Logic to deactivate the card
        // This could involve hiding the card, disabling its components, etc.
        gameObject.SetActive(false);
    }

    // Method to apply a stat boost with rounds
    // This method applies a stat boost to the player's character stats
    protected void ApplyStatBoostWithRounds(CharStat stat, StatsModifier modifier)
    {
        //REMEMBER: Only use this method for round-based stat boosts. For HP, do not use this method.
        if (modifier.flatAmount == 0 && modifier.percentAmount == 0) return;

        float currentValue = playableListInforSO.player.charStatSO.GetStat(stat);
        float boostValue = modifier.flatAmount;

        if (modifier.percentAmount != 0)
        {
            boostValue += currentValue * (modifier.percentAmount / 100f);
        }

        if (modifier.numberOfRounds > 0)
        {
            // Use round-based stat boost
            playableListInforSO.player.charStatSO.SetStatWithRounds(stat, boostValue, modifier.numberOfRounds);
        }
        else
        {
            // Permanent boost
            // Use this if you want to apply a permanent boost
            // playableListInforSO.player.charStatSO.SetStat(stat, boostValue);
            Debug.LogWarning("Setting stat with zero rounds is not supported.");
        }
    }
}
