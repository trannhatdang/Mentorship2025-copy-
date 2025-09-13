using UnityEngine;

namespace CardsScreen
{
	public enum CardsScreenTabs
	{
		inventoryTab,
		deckTab
	}
	public class CardsScreenManager : MonoBehaviour
	{
		[SerializeField] GameObject _deckTab;
		[SerializeField] GameObject _inventoryTab;

		public void ChangeTab(CardsScreenTabs tab)
		{
			switch(tab)
			{
				case CardsScreenTabs.inventoryTab:
					_inventoryTab.SetActive(true);
					_deckTab.SetActive(false);
					break;
				case CardsScreenTabs.deckTab:
					_inventoryTab.SetActive(false);
					_deckTab.SetActive(true);
					break;
				default:
					break;
			}
		}
	}
}
