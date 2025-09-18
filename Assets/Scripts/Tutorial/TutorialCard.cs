using UnityEngine;
using UnityEngine.UI;

public class TutorialCard : MonoBehaviour
{
	[SerializeField] InterruptTNEventChannelSO _onInterruptTN;
	[SerializeField] CardBaseEventChannelSO _onUseCardEventChannel;

	private CardBase _card;

	void Start()
	{
		_card = GetComponent<CardBase>();
	}
	void OnEnable()
	{
		_onUseCardEventChannel.EventChannel += OnUseCard;
	}
	void OnDisable()
	{
		_onUseCardEventChannel.EventChannel -= OnUseCard;
	}
	public void OnUseCard(CardBase card)
	{
		if(card != _card)
		{
			return;
		}
		_onInterruptTN.RaiseEvent(InterruptTN.CARDS);
 	}
} 
