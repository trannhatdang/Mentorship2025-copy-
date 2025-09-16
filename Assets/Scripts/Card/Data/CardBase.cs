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
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public abstract class CardBase : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    protected CardEffectController _playerCardEffectController;
    protected CardEffectController _enemyCardEffectController;
    // [SerializeField] protected AudioClipSO _cardSelectSFX;
    [SerializeField] protected PlayAudioEventSO playAudioEventChannel;
    [SerializeField] protected CardInfoSO cardInfo; // Serialized field for card information

    // Used to get player, enemy.
    [SerializeField] protected PlayableListInforSO playableListInforSO;
    [SerializeField] protected VoidEventChannelSO onUseCardUIEventChannel; // Event channel for card usage
    [SerializeField] protected BoolEventChannelSO setCardInteractableEventChannel;
    [SerializeField] protected CardBaseEventChannelSO onUseCardEventChannel;

    protected CardUIBase thisCardUI;
    protected RectTransform cardSlot;
    protected CardContainer cardContainer;

    public bool Interactable { get; private set; }

    // Constructor to initialize the card with its information
    public CardBase(CardInfoSO cardInfo)
    {
        this.cardInfo = cardInfo;
    }

    protected virtual void Awake()
    {
        thisCardUI = GetComponent<CardUIBase>();
        Interactable = true;
    }

    protected virtual void Start()
    {
        _playerCardEffectController = playableListInforSO.player.cardEffectController;
        _enemyCardEffectController = playableListInforSO.enemy.cardEffectController;
    }
    protected virtual void OnEnable()
    {
        onUseCardUIEventChannel.EventChannel += PlayCardSelectSFX;
        setCardInteractableEventChannel.EventChannel += SetInteractable;
    }
    protected virtual void OnDisable()
    {
        CardDetailPopupManager.Instance?.HideCardDetail();
        onUseCardUIEventChannel.EventChannel -= PlayCardSelectSFX;
        setCardInteractableEventChannel.EventChannel -= SetInteractable;
    }

    public void SetInteractable(bool val)
    {
        Interactable = val;
    }
    public void SetCardContainer(CardContainer container)
    {
        cardContainer = container;
    }
    public void SetCardSlot(RectTransform slot)
    {
        cardSlot = slot;
        transform.SetParent(slot);
        AlignToSlot();
    }
    public void AlignToSlot()
    {
        RectTransform rect = transform as RectTransform;
        if (Vector3.Distance(rect.position, cardSlot.position) <= 0.01f)
        {
            return;
        }

        setCardInteractableEventChannel.RaiseEvent(false);
        // Move anim.
        rect.DOAnchorPos3D(rect.parent.InverseTransformPoint(cardSlot.position), 0.25f).SetEase(Ease.InOutQuad);

        // Rotate anim.
        float rotateAngle = 30f;
        if (rect.position.x - cardSlot.position.x > 0)
        {
            transform.localRotation = Quaternion.Euler(0, 0, rotateAngle);
        }
        else
        {
            transform.localRotation = Quaternion.Euler(0, 0, -rotateAngle);
        }

        rect.DOLocalRotate(Vector3.zero, 0.25f)
        .OnComplete(() =>
        {
            rect.localRotation = Quaternion.Euler(0, 0, 0);
            setCardInteractableEventChannel.RaiseEvent(true);
        });
    }
    public void AlignToDeck(RectTransform deck)
    {
        setCardInteractableEventChannel.RaiseEvent(false);
        RectTransform rect = transform as RectTransform;
        SetCardSlot(deck);
        rect.DOAnchorPos3D(rect.parent.InverseTransformPoint(deck.position), .15f).SetEase(Ease.InOutQuad);

        // Rotate anim.
        float rotateAngle = 30f;
        if (rect.position.x - cardSlot.position.x > 0)
        {
            transform.localRotation = Quaternion.Euler(0, 0, rotateAngle);
        }
        else
        {
            transform.localRotation = Quaternion.Euler(0, 0, -rotateAngle);
        }

        rect.DOLocalRotate(Vector3.zero, 0.15f / 2)
        .OnComplete(() =>
        {
            rect.localRotation = Quaternion.Euler(0, 0, 0);
        });

        rect.localScale = Vector3.zero;

        rect.DOScale(Vector3.one, .15f / 2).
            OnComplete(() =>
            {
                rect.DOScale(Vector3.zero, .15f / 2).
                    OnComplete(() =>
                    {
                        rect.gameObject.SetActive(false);
                        rect.localScale = Vector3.one;
                    });
            });
        setCardInteractableEventChannel.RaiseEvent(true);
    }
    public void AlignToDiscard(RectTransform discard)
    {
        setCardInteractableEventChannel.RaiseEvent(false);
        RectTransform rect = transform as RectTransform;
        SetCardSlot(discard);
        rect.DOAnchorPos3D(rect.parent.InverseTransformPoint(discard.position), .25f).SetEase(Ease.InOutQuad);

        // Rotate anim.
        float rotateAngle = 30f;
        if (rect.position.x - cardSlot.position.x > 0)
        {
            transform.localRotation = Quaternion.Euler(0, 0, rotateAngle);
        }
        else
        {
            transform.localRotation = Quaternion.Euler(0, 0, -rotateAngle);
        }


        rect.DOScale(Vector3.zero, .25f).
            OnComplete(() =>
            {
                rect.gameObject.SetActive(false);
                rect.localScale = Vector3.one;
                setCardInteractableEventChannel.RaiseEvent(true);
            });

    }
    public void PlayCardSelectSFX()
    {
        // Debug.Log("play sfx");
        // playAudioEventChannel.RaiseEvent(_cardSelectSFX);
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
        cardContainer?.RemoveCardFromHand(this);
        playableListInforSO.player.IsUseCard();
        return this.cardInfo;
    }
    public CardInfoSO GetCardInfo()
    {
        return this.cardInfo;
    }

    // Method to handle mouse down events
    // This method applies the card's effect and deactivates the card
    public bool OnUseCard()
    {
        if (!Interactable)
        {
            return false;
        }

        // Implement the effect logic for BirthdayPresent here
        // Check if the current fp is enough to use this card
        if (playableListInforSO.player.fPInforSO.currentFP < cardInfo.fpCost)
        {
            Debug.LogWarning("Not enough FP to use card.");

            // ObjectPoolManager.GetPoolingObject<CombatTextManager>()?.
            // GetCombatTextEffect("NOT ENOUGH FP", (transform as RectTransform).position, isWorldPos: false);
            ObjectPoolManager.GetPoolingObject<NotiPopup>()?.DisplayNoti("Not enough FP to use card.");
            return false; // Not enough FP to apply the effect
        }

        // Check if the player is Disarmed and trying to use an Anger card
        if (playableListInforSO.player.cardEffectController.ContainDisArmEffect() && cardInfo.emotionChange == EmotionState.Anger)
        {
            Debug.LogWarning("You are Disarmed! Cannot use Anger cards.");
            ObjectPoolManager.GetPoolingObject<NotiPopup>()?.DisplayNoti("You are Disarmed! Cannot use Anger cards.");
            return false; // Cannot use Anger cards when Disarmed
        }

        setCardInteractableEventChannel.RaiseEvent(false);
        // Prevent drawing new cards while this card is being used.
        if (cardContainer != null)
        {
            cardContainer.CanDrawCard = false;
        }

        UpdateCardUIEvent.ReduceCurNum();

        // Deduct the FP cost, both logically and visually
        playableListInforSO.player.fPInforSO.OnChangeFPEvent?.Invoke(-cardInfo.fpCost);
        playableListInforSO.player.fPInforSO.OnEndChangeFPEvent?.Invoke();

        ObjectPoolManager.GetPoolingObject<ClickedCardEffectManager>()?
            .GetClickEffect(transform as RectTransform, () =>
            {
                // After the click effect is done, apply the card effect
                GetEffect();
                if (cardContainer != null)
                {
                    cardContainer.CanDrawCard = true;
                }
                setCardInteractableEventChannel.RaiseEvent(true);
                // Inactive card.
                thisCardUI.OnUseCard();
            });

        if (!ObjectPoolManager.GetPoolingObject<ClickedCardEffectManager>())
        {
            setCardInteractableEventChannel.RaiseEvent(true);
        }
	onUseCardEventChannel.RaiseEvent(this);

        // Inactive card.
        // thisCardUI.OnUseCard();
        return true;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!Interactable)
        {
            return;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!Interactable)
        {
            return;
        }

        RectTransform rectTransform = transform as RectTransform;
        rectTransform.position += (Vector3)eventData.delta;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!Interactable)
        {
            return;
        }

        if (!OnUseCard())
        {
            AlignToSlot();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
	// Debug.Log("hi");
	if(!Interactable)
	{
		return;
	}

	OnUseCard();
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
