using System.Collections.Generic;

public enum CharStat
{
    ATK,
    DEF,
    Dodge,
    Crit,
}
public static class CharStatUtils
{
    private static List<CharStat> _statList = new List<CharStat>
    {
        CharStat.ATK,
        CharStat.DEF,
        CharStat.Dodge,
        CharStat.Crit,
    };
    
    public static List<CharStat> GetStatList()
    {
        return _statList;
    }
}
