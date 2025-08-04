/*    
    * CardDetailPopup.cs
    * This script manages the card detail popup, displaying information about a card when it is hovered over.
    * It initializes the popup with card details and provides methods to show and hide the popup.
*/
using UnityEngine;
using TMPro;
public class CardDetailPopup : MonoBehaviour
{
    public TextMeshProUGUI cardNameText; // Text component for displaying the card name
    public TextMeshProUGUI cardDescriptionText; // Text component for displaying the card description
    public TextMeshProUGUI cardEffectText; // Text component for displaying the card effect description
    public TextMeshProUGUI cardFpText; // Text component for displaying the card FP

    /*    * InitializeCardDetail
        * This method initializes the card detail popup with the provided CardInfoSO.
        * It sets the text components with the corresponding values from the cardInfo scriptable object.
        * @param cardInfo The CardInfoSO containing the card details to display.
    */
    private void Awake()
    {
        CardDetailPopupManager.Instance.RegisterCardDetail(this);
        gameObject.SetActive(false);
    }
    public void InitializeCardDetail(CardInfoSO cardInfo)
    {
        if (cardInfo != null)
        {
            cardNameText.text = cardInfo.cardName;
            cardDescriptionText.text = cardInfo.cardDescription;
            cardEffectText.text = cardInfo.cardEffectDescription;
            cardFpText.text = "FP: " + cardInfo.fpCost.ToString();
        }
        else
        {
            Debug.LogWarning("CardInfoSO is null. Cannot initialize card details.");
        }
    }

    /* ShowPopup
        * This method activates the popup game object to make it visible.
        * It should be called when the card is hovered over to display its details.
    */
    public void ShowPopup()
    {
        gameObject.SetActive(true);
    }

    public void HidePopup()
    {
        gameObject.SetActive(false);
    }
}
