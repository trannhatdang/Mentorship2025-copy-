using System.Collections.Generic;
using UnityEngine;
class CardContainer : ChoicePanel 
{
    [Header("User Card Management")]
    [SerializeField] private List<CardBase> _userCards = new List<CardBase>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
