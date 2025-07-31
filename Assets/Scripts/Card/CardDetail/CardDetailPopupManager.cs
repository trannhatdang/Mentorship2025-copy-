/*
    * CardDetailPopupManager.cs
    * This script manages the card detail popup, allowing it to be shown and hidden.
    * It uses a singleton pattern to ensure only one instance exists throughout the game.
*/
using UnityEngine;

public class CardDetailPopupManager : MonoBehaviour
{
    public static CardDetailPopupManager Instance { get; private set; } // Singleton instance
    [SerializeField] private CardDetailPopup cardDetailPopup; // Reference to the CardDetailPopup component

    private void Awake()
    {
        Instance = this;
        // DontDestroyOnLoad(gameObject); // Ensure this manager persists across scenes
    }

    /* ShowCardDetail
        * This method initializes the card detail popup with the provided CardInfoSO.
        * It positions the popup near the mouse cursor and shows it.
        * @param cardInfo The CardInfoSO containing the card details to display.
    */
    public void ShowCardDetail(CardInfoSO cardInfo)
    {
        if (cardDetailPopup != null)
        {
            cardDetailPopup.InitializeCardDetail(cardInfo);
            // cardDetailPopup.transform.position = Input.mousePosition + new Vector3(200, 0, 0); // Position the popup at the mouse position
            cardDetailPopup.ShowPopup();
        }
        else
        {
            Debug.LogWarning("CardDetailPopup is not assigned in the CardDetailPopupManager.");
        }
    }

    /* HideCardDetail
        * This method hides the card detail popup.
        * It checks if the popup is assigned before attempting to hide it.
    */
    public void HideCardDetail()
    {
        if (cardDetailPopup != null)
        {
            cardDetailPopup.HidePopup();
        }
        else
        {
            Debug.LogWarning("CardDetailPopup is not assigned in the CardDetailPopupManager.");
        }
    }

}
