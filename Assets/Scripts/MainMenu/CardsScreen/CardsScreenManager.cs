using UnityEngine;

namespace CardsScreen
{
	public enum CardsScreenTabs
	{
		addCardTab,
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
				case CardsScreenTabs.addCardTab:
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
