using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;

public enum CharStat
{
    ATK, // ATK = 10f -> damage deal 10f
    DEF, // DEF = 10f -> damage taken 10f less, ex: foe's attack is 20f, player has DEF 10f, player takes 10f damage.
    Dodge, // Dodge = 10f -> 10% chance to dodge an attack
    Crit, // Crit = 10f -> 10% chance to deal double damage
}


// A helper class to hold the queue and the lock for each stat.
public class StatProcessor
{
    public readonly ConcurrentQueue<float> ValueQueue = new ConcurrentQueue<float>();

    // A lock that works with async/await. Initial count of 1 means it's "unlocked".
    public readonly SemaphoreSlim Lock = new SemaphoreSlim(1, 1);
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
