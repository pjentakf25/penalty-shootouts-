using System.Linq;
using PenaltyShootout.Core;
using PenaltyShootout.Data;

namespace PenaltyShootout.Scenes;

/// <summary>Společné přechody mezi scénami během zápasu.</summary>
public static class MatchFlow
{
    /// <summary>Začne zápas: postaví prostředí s barvami týmů a pošle na značku prvního střelce.</summary>
    public static void Start(PenaltyGame game, MatchState match)
    {
        game.SetArena(match.Arena, match.Home.Shirt, match.Away.Shirt);
        NextHomeKick(game, match);
    }

    /// <summary>Na řadě je hráč: buď výběr střelce, nebo (auto) rovnou na značku.</summary>
    public static void NextHomeKick(PenaltyGame game, MatchState match)
    {
        if (match.AutoPick)
            game.Scenes.Change(new PenaltyScene(game, match, true, match.RecommendedKicker()));
        else
            game.Scenes.Change(new KickerSelectScene(game, match));
    }

    /// <summary>Rychlý zápas: náhodné týmy, 3 penalty, střelce vybírá hra.</summary>
    public static MatchState QuickMatch(Difficulty difficulty = Difficulty.Normal)
    {
        var teams = TeamDatabase.Teams;
        var home = teams[Rng.Shared.Next(teams.Count)];
        // soupeř podobné síly, ať je to vyrovnané
        var away = teams.Where(t => t != home)
            .OrderBy(t => System.Math.Abs(t.Strength - home.Strength) + Rng.Range(0, 14))
            .First();
        var arena = ArenaStyle.All[Rng.Shared.Next(ArenaStyle.All.Length)];
        return new MatchState(home, away, home.BestKeeper, difficulty.KeeperFor(away), arena)
        {
            Difficulty = difficulty,
            RegularRounds = 3,
            AutoPick = true,
        };
    }
}
