using System.ComponentModel;
using UnityEngine;

[CreateAssetMenu(fileName = "CardStageHoldSO", menuName = "Scriptable Objects/CardStageHoldSO")]
public class CardStageHoldSO : ScriptableObject
{
    [Header("Stage Slot")]
    [Description("The stage slot holding these cards")]
    public StageSlotInfoSO cardStageHoldSlots;
    [Header("Cards Held")]
    [Description("List of card that can be held in this stage slot.")]
    public CardInfoSO[] cardHoldEachStage;
}
