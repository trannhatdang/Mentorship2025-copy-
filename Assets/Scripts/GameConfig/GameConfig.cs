// This class is used to define game configuration settings.
public class GameConfig
{
    // This means that the opposed emotion will increase damage by 50%.
    public const float OpposedEmotionIncDam = 200f;

    // This means that the critical hit will increase damage by 25%.
    public const float CritIncDam = 25f;

    public const int PlayableMaxNumInComBat = 2;

    public static bool IsFirstGame = true;
    public static bool IsFirstWinEnemy = false;

    public static bool IsFirstTimeOpeningUpgrades = false;
}
