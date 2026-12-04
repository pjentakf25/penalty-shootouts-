using System.Collections.Generic;
using System.Linq;
using PenaltyShootout.Core;

namespace PenaltyShootout.Data;

/// <summary>Obtížnost = jak dobrý brankář chytá za soupeře (srozumitelnější než vybírat jméno brankáře).</summary>
public enum Difficulty { Easy, Normal, Hard }

public static class DifficultyExtensions
{
    public static readonly Difficulty[] All = { Difficulty.Easy, Difficulty.Normal, Difficulty.Hard };

    public static string Czech(this Difficulty d) => d switch
    {
        Difficulty.Easy => "Lehká",
        Difficulty.Normal => "Normální",
        _ => "Těžká",
    };

    public static string Description(this Difficulty d) => d switch
    {
        Difficulty.Easy => "Slabší brankář soupeře a tvůj chytá líp. Ideální na začátek.",
        Difficulty.Normal => "Běžný brankář - musíš mířit k tyčím.",
        _ => "Chytá jednička soupeře. Pro zkušené střelce.",
    };

    /// <summary>Pomoc hráči: o kolik je soupeřův brankář horší a tvůj lepší (v bodech ratingu).</summary>
    public static int Help(this Difficulty d) => d switch
    {
        Difficulty.Easy => 10,
        Difficulty.Normal => 0,
        _ => -5,
    };

    /// <summary>Kterého brankáře soupeř postaví.</summary>
    public static Goalkeeper KeeperFor(this Difficulty d, Team t)
    {
        var sorted = t.Keepers.OrderBy(k => k.Rating).ToList();
        return d switch
        {
            Difficulty.Easy => sorted[0],
            Difficulty.Normal => sorted[sorted.Count / 2],
            _ => sorted[^1],
        };
    }
}

/// <summary>Pohár: 3 vyřazovací zápasy proti čím dál silnějším soupeřům.</summary>
public sealed class Cup
{
    public static readonly string[] StageNames = { "Čtvrtfinále", "Semifinále", "Finále" };

    public Team Player { get; }
    public Difficulty Difficulty { get; }
    public List<Team> Opponents { get; }
    public List<Arena> Arenas { get; }
    public int Stage { get; private set; }

    public Cup(Team player, Difficulty difficulty)
    {
        Player = player;
        Difficulty = difficulty;

        // soupeři ze stejné soutěže, když jich je dost, jinak ze všech
        var pool = TeamDatabase.Teams.Where(t => t != player && t.Category == player.Category).ToList();
        if (pool.Count < StageNames.Length) pool = TeamDatabase.Teams.Where(t => t != player).ToList();
        Opponents = pool.OrderBy(_ => Rng.Value).Take(StageNames.Length).OrderBy(t => t.Strength).ToList();

        Arenas = new List<Arena> { Arena.StadiumDay, Arena.Park, Arena.Winter, Arena.StadiumNight }
            .OrderBy(_ => Rng.Value).Take(StageNames.Length - 1).ToList();
        Arenas.Add(Arena.StadiumNight); // finále vždy pod reflektory
        if (Arenas[0] == Arena.StadiumNight && Arenas[1] == Arena.StadiumNight) Arenas[0] = Arena.StadiumDay;
    }

    public string StageName => StageNames[Stage];
    public bool IsFinal => Stage == StageNames.Length - 1;

    public MatchState CreateMatch() =>
        new(Player, Opponents[Stage], Player.BestKeeper, Difficulty.KeeperFor(Opponents[Stage]), Arenas[Stage])
        {
            Cup = this,
            Difficulty = Difficulty,
        };

    public void Advance() => Stage++;
}
