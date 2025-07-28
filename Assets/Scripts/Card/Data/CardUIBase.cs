/*
CREATED BY: Son
DATE: 2025-07-28 
DESCRIPTION: Base class for card UI. All the card UI classes should inherit from this class.
This class provides a shared way to initialize card UI elements and handle common functionality.
Other special UI functionality of each derived classes can be added in their respective classes.
*/
using UnityEngine;
using DG.Tweening;
using TMPro;
public class CardUIBase : MonoBehaviour
{
    [SerializeField] protected CardInfoSO cardInfo; // Reference to the card information scriptable object
    [SerializeField] protected TextMeshProUGUI cardNameText; // Text component for displaying the card name
    [SerializeField] protected TextMeshProUGUI cardDescriptionText; // Text component for displaying the card description
    [SerializeField] protected TextMeshProUGUI cardEffectText; // Text component for displaying the card effect description
    [SerializeField] protected TextMeshProUGUI cardFpText; // Text component for displaying the card FP cost

    void Start()
    {
    }

    /*
    This method initializes the card UI with the card information.
    It sets the text components with the corresponding values from the cardInfo scriptable object.
    This method can be overridden in derived classes to provide specific initialization logic.
    */
    protected virtual void InitializeCardUI()
    {
        // This method can be overridden in derived classes to provide specific initialization logic
        // Initialize the card UI with the card information
        if (cardInfo != null)
        {
            cardNameText.text = cardInfo.cardName;
            cardDescriptionText.text = cardInfo.cardDescription;
            cardEffectText.text = cardInfo.cardEffectDescription;
            cardFpText.text = "FP: " + cardInfo.fpCost.ToString();
        }
    }

    /* 
    This method is called when the card is clicked.
    Performs an animation to scale the card down to zero before deactivating it.
    */
    public void OnMouseDown()
    {
        transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.InOutCirc);
    }
}
