using UnityEngine;

public class TheCornerShadow : CardBase
{
    [SerializeField] private DiscardPileSO _discardPileSO;
    public TheCornerShadow(CardInfoSO cardInfo) : base(cardInfo)
    {
    }
    public override CardInfoSO GetEffect()
    {
        base.GetEffect();

        // Get the list of discarded cards from the DiscardPileSO
        var discardedCards = _discardPileSO.GetDiscardedCards();

        if (discardedCards.Count == 0)
        {
            Debug.Log("<ForgottenTreasure>: No cards in the discard pile to retrieve.");
            return this.cardInfo;
        }
        // if (cardsInHand.Count >= 4)
        // {
        //     string cardNamesInHand = cardsInHand.Count > 0 ? string.Join(", ", cardsInHand.ConvertAll(card => card.GetCardInfo().cardName)) : "No cards";
        //     Debug.Log("<ForgottenTreasure>: Cannot retrieve card. Hand is full. Current hand: " + cardNamesInHand);
        //     return this.cardInfo;
        // }
        // Randomly select a card from the discarded cards
        int randomIndex = Random.Range(0, discardedCards.Count); 
        while(discardedCards[randomIndex] == this) // Ensure we don't pick the ForgottenTreasure card itself
        {
            randomIndex = Random.Range(0, discardedCards.Count);
        }
        CardBase retrievedCard = discardedCards[randomIndex];
        // Add the retrieved card to the hand
        if(retrievedCard == null)
        {
            Debug.LogWarning("<ForgottenTreasure>: Retrieved card is null. This should not happen.");
            return this.cardInfo;
        }
        bool added = cardContainer.AddCardDirectlyToHand(retrievedCard);
        Debug.Log(added);
        if (added)
        {
            // Remove the retrieved card from the discard pile
            discardedCards.RemoveAt(randomIndex);
            Debug.Log("<ForgottenTreasure>: Retrieved card '" + retrievedCard.GetCardInfo().cardName + "' from the discard pile.");
        }
        else
        {
            Debug.Log("<ForgottenTreasure>: Failed to add the retrieved card to hand. Hand might be full or duplicate limit reached.");
        }

        // Register into the SynergyManager to check for synergies
        SynergyManager.Instance.RegisterCard(cardInfo);

        // Change the player's emotion to Joy
        // The UI is handler by the EmotionHandler also
        if(!SynergyManager.Instance.isSpecialEmotion) playableListInforSO.player.GetEmotionHandler().Change2FearEmotion();
        return this.cardInfo;
    } 
}
