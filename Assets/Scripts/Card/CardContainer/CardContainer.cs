using System.Collections.Generic;
using UnityEngine;
public class CardContainer : MonoBehaviour 
{
    [Header("User Card Management")]
    [SerializeField] private List<CardBase> _userCards = new List<CardBase>();
    public ChoicePanel choicePanel;
}
