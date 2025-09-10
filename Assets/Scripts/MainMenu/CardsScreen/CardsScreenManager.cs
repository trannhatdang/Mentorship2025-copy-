using UnityEngine;

namespace CardsScreen
{
	public enum CardsScreenTabs
	{
		inventoryTab,
		cardInfoTab
	}
	public class CardsScreenManager : MonoBehaviour
	{
		[SerializeField] GameObject _addCardTab;
		[SerializeField] GameObject _cardInfoTab;

		public void ChangeTab(CardsScreenTabs tab)
		{
			switch(tab)
			{
				case CardsScreenTabs.inventoryTab:
					_addCardTab.SetActive(true);
					_cardInfoTab.SetActive(false);
					break;
				case CardsScreenTabs.cardInfoTab:
					_addCardTab.SetActive(false);
					_cardInfoTab.SetActive(true);
					break;
				default:
					break;
			}
		}
	}
}
