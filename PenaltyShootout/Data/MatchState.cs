using System.Collections.Generic;
using System.Linq;
using PenaltyShootout.Gameplay;

namespace PenaltyShootout.Data;

public sealed class KickRecord
{
    public Kicker Kicker { get; init; }
    public ShotOutcome Outcome { get; init; }
    public bool Scored => Outcome.IsGoal();
}

/// <summary>
/// Stav penaltového rozstřelu: 5 sérií, střídá se domácí (hráč) a soupeř (AI).
/// Při nerozhodném stavu následuje náhlá smrt.
/// </summary>
public sealed class MatchState
{
    public const int DefaultRounds = 5;

    /// <summary>Počet penalt na tým před náhlou smrtí (rychlý zápas = 3).</summary>
    public int RegularRounds { get; init; } = DefaultRounds;

    /// <summary>Když je true, střelce vybírá hra sama (rychlejší, jednodušší).</summary>
    public bool AutoPick { get; set; }

    public Difficulty Difficulty { get; init; } = Difficulty.Normal;

    /// <summary>Pohár, do kterého zápas patří (null = samostatný zápas).</summary>
    public Cup Cup { get; init; }

    public Team Home { get; }
    public Team Away { get; }
    public Goalkeeper HomeKeeper { get; }
    public Goalkeeper AwayKeeper { get; }
    public Arena Arena { get; }

    public List<KickRecord> HomeKicks { get; } = new();
    public List<KickRecord> AwayKicks { get; } = new();

    public MatchState(Team home, Team away, Goalkeeper homeKeeper, Goalkeeper awayKeeper, Arena arena)
    {
        Home = home;
        Away = away;
        HomeKeeper = homeKeeper;
        AwayKeeper = awayKeeper;
        Arena = arena;
    }

    public int HomeGoals => HomeKicks.Count(k => k.Scored);
    public int AwayGoals => AwayKicks.Count(k => k.Scored);

    /// <summary>Číslo série, která se právě hraje (1, 2, ...).</summary>
    public int Round => HomeKicks.Count + 1;

    public bool SuddenDeath => HomeKicks.Count >= RegularRounds;

    /// <summary>Každý hráč kope jednou; když se vystřídají všichni, začíná se znovu.</summary>
    public bool IsUsed(Kicker k)
    {
        int n = Home.Kickers.Count;
        int cycleStart = HomeKicks.Count / n * n;
        return HomeKicks.Skip(cycleStart).Any(r => r.Kicker == k);
    }

    public KickRecord HomeRecordOf(Kicker k) => HomeKicks.LastOrDefault(r => r.Kicker == k);

    /// <summary>Nejlepší ještě nepoužitý střelec – hra ho doporučí / vybere sama.</summary>
    public Kicker RecommendedKicker() =>
        Home.Kickers.Where(k => !IsUsed(k)).OrderByDescending(k => k.PenaltySkill).First();

    /// <summary>Nový zápas se stejnými týmy a nastavením (odveta).</summary>
    public MatchState Rematch() =>
        new(Home, Away, HomeKeeper, AwayKeeper, Arena)
        {
            RegularRounds = RegularRounds, AutoPick = AutoPick, Difficulty = Difficulty, Cup = Cup,
        };

    public Kicker NextAwayKicker()
    {
        var order = Away.PenaltyOrder;
        return order[AwayKicks.Count % order.Count];
    }

    public void Record(bool home, Kicker kicker, ShotOutcome outcome)
    {
        var rec = new KickRecord { Kicker = kicker, Outcome = outcome };
        (home ? HomeKicks : AwayKicks).Add(rec);
    }

    /// <summary>Může tahle penalta rozhodnout zápas (gólem nebo neproměněním)?</summary>
    public bool IsDecisive(bool home)
    {
        var list = home ? HomeKicks : AwayKicks;
        foreach (var o in new[] { ShotOutcome.Goal, ShotOutcome.Wide })
        {
            list.Add(new KickRecord { Outcome = o });
            bool done = IsFinished(out _);
            list.RemoveAt(list.Count - 1);
            if (done) return true;
        }
        return false;
    }

    /// <summary>Je rozhodnuto? Pokud ano, vrátí vítěze.</summary>
    public bool IsFinished(out bool homeWins)
    {
        homeWins = false;
        int h = HomeGoals, a = AwayGoals;
        int hk = HomeKicks.Count, ak = AwayKicks.Count;

        if (hk <= RegularRounds && ak <= RegularRounds)
        {
            int hRemaining = RegularRounds - hk;
            int aRemaining = RegularRounds - ak;
            if (h > a + aRemaining) { homeWins = true; return true; }
            if (a > h + hRemaining) { homeWins = false; return true; }
            return false;
        }

        // náhlá smrt – rozhoduje se vždy po kompletní sérii
        if (hk == ak && h != a)
        {
            homeWins = h > a;
            return true;
        }
        return false;
    }
}
