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
using UnityEngine.EventSystems;
public class CardUIBase : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerMoveHandler
{
    [SerializeField] protected PlayableListInforSO playableListInforSO; // Reference to the playable list information scriptable object
    [SerializeField] protected CardInfoSO cardInfo; // Reference to the card information scriptable object
    [SerializeField] protected TextMeshProUGUI cardNameText; // Text component for displaying the card name
    // [SerializeField] protected VoidEventChannelSO onUseCardEventChannel; // Event channel for card usage
    [SerializeField] protected TextMeshProUGUI cardShortDescriptionText; // Text component for displaying the card short description
    // Description and effect text components goes to hover UI
    // [SerializeField] protected TextMeshPro cardDescriptionText; // Text component for displaying the card description
    // [SerializeField] protected TextMeshPro cardEffectText; // Text component for displaying the card effect description
    [SerializeField] protected GameObject _notEnoughFPUI; // UI to show when not enough FP
    [SerializeField] protected TextMeshProUGUI cardFpText; // Text component for displaying the card FP cost
    private bool _showingDetail;
    private Vector3 _originalScale;
    private CardBase _cardBase;

    // void Update()
    // {
    //     CheckFPStatus(); // Check the FP status and update the UI accordingly
    // }
    protected virtual void Start()
    {
        // CheckFPStatus(); // Check the FP status when the card UI is enabled
        // playableListInforSO.player.fPInforSO.OnEndChangeFPEvent += CheckFPStatus;
        _cardBase = this.gameObject.GetComponent<CardBase>();
    }
    protected virtual void OnDestroy()
    {
        // Debug.Log(playableListInforSO);
        if(playableListInforSO.player != null) playableListInforSO.player.fPInforSO.OnEndChangeFPEvent -= CheckFPStatus;
    }
    private void CheckFPStatus()
    {
        if (playableListInforSO.player.fPInforSO.currentFP < cardInfo.fpCost)
        {
            // Show the not enough FP UI
            if (_notEnoughFPUI != null)
            {
                // _notEnoughFPUI.SetActive(true);
            }
            else
            {
                Debug.LogWarning("Not enough FP UI is not assigned.");
            }
        }
        else
        {
            // Hide the not enough FP UI if it was previously shown
            if (_notEnoughFPUI != null)
            {
                // _notEnoughFPUI.SetActive(false);`
            }
        }
    }
    // protected virtual void OnDisable()
    // {
    //     // Unsubscribe from the onUseCard event channel
    //     onUseCardEventChannel.EventChannel -= OnUseCard;
    // } 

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
            if (cardNameText == null || cardFpText == null || cardShortDescriptionText == null)
            {
                Debug.LogWarning("One or more UI components are not assigned.");
                return;
            }
            cardNameText.text = cardInfo.cardName;
            // cardDescriptionText.text = cardInfo.cardDescription;
            // cardEffectText.text = cardInfo.cardEffectDescription;
            cardFpText.text = "-" + cardInfo.fpCost.ToString() + " FP";
            cardShortDescriptionText.text = cardInfo.shortDescription;
        }
        _originalScale = transform.localScale;
        _cardBase = this.gameObject.GetComponent<CardBase>();
    }

    /* 
    This method is called when the card is clicked.
    Performs an animation to scale the card down to zero before deactivating it.
    */
    public void OnUseCard()
    {
        gameObject.SetActive(false); // Deactivate the card UI 
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Handle mouse enter event, e.g., show hover UI with card details
        // Debug.Log("Mouse entered card: " + cardInfo.cardName);

        if (!_cardBase.Interactable)
        {
            return;
        }
        _showingDetail = true;
        transform.DOScale(new Vector3(_originalScale.x * 1.1f, _originalScale.y * 1.1f, _originalScale.z), 0.2f).SetEase(Ease.OutBack); // Scale up the card
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (!_cardBase.Interactable)
        {
            return;
        }
        if (CardDetailPopupManager.Instance == null)
        {
            Debug.LogWarning("CardDetailPopupManager instance is not available.");
            return;
        }

        if (_showingDetail)
        {
            Vector3 offset = new Vector3(0, 155f, 0);
            CardDetailPopupManager.Instance.ShowCardDetail(cardInfo, (Vector3)eventData.position + offset); // Show card detail popup
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // Handle mouse exit event, e.g., hide hover UI
        // Debug.Log("Mouse exited card: " + cardInfo.cardName);
        _showingDetail = false;
        if (!_cardBase.Interactable)
        {
            return;
        }

        if (CardDetailPopupManager.Instance == null)
        {
            Debug.LogWarning("CardDetailPopupManager instance is not available.");
        }
        else
        {
            CardDetailPopupManager.Instance.HideCardDetail(); // Hide card detail popup
        }
        transform.DOScale(_originalScale, 0.2f).SetEase(Ease.OutBack); // Scale down the card

    }


    public void OnBeginDrag(PointerEventData eventData)
    {
    }

    public void OnDrag(PointerEventData eventData)
    {
        _showingDetail = false;
        if (!_cardBase.Interactable)
        {
            return;
        }

        if (CardDetailPopupManager.Instance == null)
        {
            Debug.LogWarning("CardDetailPopupManager instance is not available.");
        }
        else
        {
            CardDetailPopupManager.Instance.HideCardDetail(); // Hide card detail popup
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
    }
}
