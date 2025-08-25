using UnityEngine;

public class CardButton : OptionsButtons
{
    [SerializeField] GameObject _tutorialPanel;
    public override void Toggle(bool val)
    {
        base.Toggle(val);

        if(!GameConfig.IsFirstTimeOpeningUpgrades)
        {
            _tutorialPanel.SetActive(true);
        }
    }
}