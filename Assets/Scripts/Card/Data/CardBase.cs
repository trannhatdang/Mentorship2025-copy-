/*
CREATED BY: Son
DATE: 2025-07-28
DESCRIPTION: Abstract base class for all card types.
This class contains the card's information and defines the basic structure for card behavior.
It includes a method to handle mouse down events, which applies the card's effect and deactivates the card.
*/
using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

public abstract class CardBase : MonoBehaviour
{
    [SerializeField] protected CardInfoSO cardInfo; // Serialized field for card information

    // Used to get player, enemy.
    [SerializeField] protected PlayableListInforSO playableListInforSO;
    [SerializeField] protected VoidEventChannelSO onUseCardUIEventChannel; // Event channel for card usage
    // Constructor to initialize the card with its information
    public CardBase(CardInfoSO cardInfo)
    {
        this.cardInfo = cardInfo;
    }
    protected virtual void OnDisable()
    {
        CardDetailPopupManager.Instance.HideCardDetail();
    }
    // Abstract method to get the effect of the card
    // This method must be implemented by derived classes to define specific card effects
    public abstract CardInfoSO GetEffect();

    // Method to handle mouse down events
    // This method applies the card's effect and deactivates the card
    public void OnMouseDown()
    {
        // Handle mouse down event for BirthdayPresent
        // First, call the get effect method
        this.GetEffect();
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
}
