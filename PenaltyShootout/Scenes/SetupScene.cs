using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using PenaltyShootout.Core;
using PenaltyShootout.Data;
using PenaltyShootout.UI;

namespace PenaltyShootout.Scenes;

/// <summary>
/// Nastavení zápasu v krocích.
/// Vlastní zápas: tvůj tým → soupeř → obtížnost → prostředí.
/// Pohár: tvůj tým → obtížnost.
/// </summary>
public sealed class SetupScene : Scene
{
    private enum Step { HomeTeam, AwayTeam, Difficulty, Arena }

    private readonly bool _cup;
    private readonly bool _quick;
    private readonly Step[] _steps;
    private int _stepIndex;
    private readonly SelectionGrid _grid = new();

    private TeamCategory _tab = TeamCategory.National;
    private List<Team> _list = new();

    private Team _home, _away;
    private Difficulty _difficulty = Difficulty.Normal;
    private int _previewArena = -1;

    private static readonly Rectangle BackRect = new(20, 20, 150, 46);

    /// <param name="quick">Rychlý zápas: jen výběr obtížnosti, týmy a hřiště jsou náhodné.</param>
    public SetupScene(PenaltyGame game, bool cup, bool quick = false) : base(game)
    {
        _cup = cup;
        _quick = quick;
        _steps = quick
            ? new[] { Step.Difficulty }
            : cup
                ? new[] { Step.HomeTeam, Step.Difficulty }
                : new[] { Step.HomeTeam, Step.AwayTeam, Step.Difficulty, Step.Arena };
        _grid.OnMove = game.Audio.Click;
        EnterStep(0);
    }

    private Step Current => _steps[_stepIndex];

    private void EnterStep(int index)
    {
        _stepIndex = index;
        _grid.Selected = 0;
        _grid.IsEnabled = _ => true;
        switch (Current)
        {
            case Step.HomeTeam:
                SetTab(_home?.Category ?? _tab, _home);
                break;
            case Step.AwayTeam:
                SetTab(_home.Category, _away);
                break;
            case Step.Difficulty:
                _grid.Count = DifficultyExtensions.All.Length;
                _grid.Columns = 3;
                _grid.RectFor = DifficultyRect;
                _grid.Selected = (int)_difficulty;
                break;
            case Step.Arena:
                _grid.Count = ArenaStyle.All.Length;
                _grid.Columns = 4;
                _grid.RectFor = ArenaRect;
                _previewArena = -1;
                break;
        }
    }

    /// <summary>Přepne záložku (Reprezentace / Česká liga / Nižší soutěže) a přestaví seznam.</summary>
    private void SetTab(TeamCategory tab, Team select = null)
    {
        _tab = tab;
        _list = TeamDatabase.InCategory(tab);
        if (Current == Step.AwayTeam) _list.Remove(_home);
        _grid.Count = _list.Count;
        _grid.Columns = 4;
        _grid.RectFor = TeamRect;
        int idx = select != null ? _list.IndexOf(select) : -1;
        _grid.Selected = idx >= 0 ? idx : 0;
    }

    private static Rectangle TabRect(int i) => new(Ui.Width / 2 - 405 + i * 275, 132, 260, 42);
    private static Rectangle TeamRect(int i) => new(42 + (i % 4) * 302, 190 + (i / 4) * 106, 290, 96);
    private static Rectangle DifficultyRect(int i) => new(Ui.Width / 2 - 580 + i * 395, 240, 370, 250);
    private static Rectangle ArenaRect(int i) => new(70 + i * 290, 470, 275, 150);

    private bool IsTeamStep => Current is Step.HomeTeam or Step.AwayTeam;

    public override void Update(float dt)
    {
        if (Current == Step.Arena)
        {
            Game.Renderer.Camera.Position = new Vector3(-9f, 5f, 24f);
            Game.Renderer.Camera.Target = new Vector3(0, 1.5f, 2f);
            if (_previewArena != _grid.Selected)
            {
                _previewArena = _grid.Selected;
                Game.SetArena(ArenaStyle.All[_previewArena], _home.Shirt, _away.Shirt);
            }
        }
        else Game.OrbitCamera();

        bool backClicked = Input.LeftClick && BackRect.Contains(Input.MousePosition);
        if (Input.Back || backClicked)
        {
            Game.Audio.Click();
            if (_stepIndex == 0) Game.Scenes.Change(new MainMenuScene(Game));
            else EnterStep(_stepIndex - 1);
            return;
        }

        if (IsTeamStep && UpdateTabs()) return;

        if (!_grid.Update()) return;
        Game.Audio.Click();

        switch (Current)
        {
            case Step.HomeTeam:
                _home = _list[_grid.Selected];
                break;
            case Step.AwayTeam:
                _away = _list[_grid.Selected];
                break;
            case Step.Difficulty:
                _difficulty = DifficultyExtensions.All[_grid.Selected];
                break;
            case Step.Arena:
                var arena = ArenaStyle.All[_grid.Selected];
                var match = new MatchState(_home, _away, _home.BestKeeper, _difficulty.KeeperFor(_away), arena)
                {
                    Difficulty = _difficulty,
                };
                MatchFlow.Start(Game, match);
                return;
        }

        if (_stepIndex + 1 < _steps.Length) EnterStep(_stepIndex + 1);
        else if (_quick) MatchFlow.Start(Game, MatchFlow.QuickMatch(_difficulty));
        else if (_cup) MatchFlow.Start(Game, new Cup(_home, _difficulty).CreateMatch());
    }

    /// <summary>Přepínání záložek: Tab / Q / E / PageUp / PageDown nebo klik. Vrací true, pokud se přepnulo.</summary>
    private bool UpdateTabs()
    {
        int t = (int)_tab, n = TeamCategoryExtensions.All.Length;
        int next = t;
        if (Input.Pressed(Keys.Tab) || Input.Pressed(Keys.E) || Input.Pressed(Keys.PageDown)) next = (t + 1) % n;
        if (Input.Pressed(Keys.Q) || Input.Pressed(Keys.PageUp)) next = (t + n - 1) % n;
        if (Input.LeftClick)
            for (int i = 0; i < n; i++)
                if (TabRect(i).Contains(Input.MousePosition)) next = i;
        if (next == t) return false;
        Game.Audio.Click();
        SetTab((TeamCategory)next);
        return true;
    }

    /// <summary>Jen pro ladicí screenshoty: otevře zadanou záložku / krok obtížnosti.</summary>
    internal SetupScene ForTour(TeamCategory tab, Team home = null, Team away = null)
    {
        if (home != null) { _home = home; _away = away; EnterStep(_cup ? 1 : 2); }
        else SetTab(tab);
        return this;
    }

    // ================================================================== DRAW

    public override void Draw(float dt)
    {
        Game.DrawWorld();
        var sb = Game.SpriteBatch;
        Ui.Begin(sb);
        Ui.Fade(sb, Color.Black * (Current == Step.Arena ? 0.1f : 0.5f));

        string title = Current switch
        {
            Step.HomeTeam => "ZA KOHO BUDEŠ HRÁT?",
            Step.AwayTeam => "PROTI KOMU?",
            Step.Difficulty => "JAK TĚŽKÉ TO CHCEŠ?",
            _ => "KDE SE BUDE HRÁT?",
        };
        Ui.Text(sb, title, new Vector2(Ui.Width / 2f, 26), Color.White, 0.75f, Align.Center, title: true);
        string mode = _quick ? "RYCHLÝ ZÁPAS" : _cup ? "POHÁR" : "VLASTNÍ ZÁPAS";
        Ui.Text(sb, _steps.Length > 1 ? $"{mode}  -  krok {_stepIndex + 1} z {_steps.Length}" : mode, new Vector2(Ui.Width / 2f, 94), Ui.Accent, 0.75f, Align.Center);

        bool backHover = BackRect.Contains(Input.MousePosition);
        Ui.Panel(sb, BackRect, backHover ? new Color(30, 55, 95, 235) : Ui.PanelColor, Color.White * 0.6f);
        Ui.Arrow(sb, new Vector2(BackRect.X + 26, BackRect.Center.Y), new Vector2(-1, 0), 22, Color.White, 4);
        Ui.Text(sb, "Zpět", new Vector2(BackRect.X + 48, BackRect.Y + 10), Color.White, 0.85f);

        switch (Current)
        {
            case Step.HomeTeam:
            case Step.AwayTeam:
                DrawTabs(sb);
                for (int i = 0; i < _list.Count; i++) Widgets.TeamCard(sb, TeamRect(i), _list[i], i == _grid.Selected);
                if (Current == Step.AwayTeam)
                    Ui.Text(sb, $"Hraješ za: {_home.Name}", new Vector2(Ui.Width - 24, 32), Color.White * 0.85f, 0.7f, Align.Right);
                Widgets.Hint(sb, "Klikni na tým     Tab - další záložka     Esc - zpět");
                break;
            case Step.Difficulty:
                for (int i = 0; i < DifficultyExtensions.All.Length; i++)
                    DifficultyCard(sb, DifficultyRect(i), DifficultyExtensions.All[i], i == _grid.Selected);
                Widgets.Hint(sb, "Klikni na obtížnost     Esc - zpět");
                break;
            case Step.Arena:
                for (int i = 0; i < ArenaStyle.All.Length; i++) ArenaCard(sb, ArenaRect(i), ArenaStyle.For(ArenaStyle.All[i]), i == _grid.Selected);
                Ui.Text(sb, $"{_home.Name}  vs  {_away.Name}", new Vector2(Ui.Width / 2f, 420), Color.White, 0.9f, Align.Center);
                Widgets.Hint(sb, "Klikni na hřiště a hraje se!     Esc - zpět");
                break;
        }

        sb.End();
    }

    private void DrawTabs(SpriteBatch sb)
    {
        for (int i = 0; i < TeamCategoryExtensions.All.Length; i++)
        {
            var cat = TeamCategoryExtensions.All[i];
            var r = TabRect(i);
            bool on = cat == _tab;
            bool hover = r.Contains(Input.MousePosition);
            Ui.Rect(sb, r, on ? Ui.Accent : hover ? new Color(40, 60, 100, 230) : Ui.PanelColor);
            if (!on) Ui.Frame(sb, r, Color.White * 0.25f, 1);
            Ui.Text(sb, cat.Czech(), new Vector2(r.Center.X, r.Y + 9), on ? new Color(20, 20, 30) : Color.White, 0.85f, Align.Center, shadow: !on);
        }
    }

    private void DifficultyCard(SpriteBatch sb, Rectangle r, Difficulty d, bool selected)
    {
        var accent = d switch { Difficulty.Easy => Ui.GoalGreen, Difficulty.Normal => Ui.Accent, _ => Ui.MissRed };
        Ui.Panel(sb, r, selected ? new Color(30, 55, 95, 240) : Ui.PanelColor, accent);
        if (selected) Ui.Frame(sb, r, accent, 3);

        Ui.Text(sb, d.Czech().ToUpperInvariant(), new Vector2(r.Center.X, r.Y + 22), accent, 0.65f, Align.Center, title: true);
        Widgets.Stars(sb, new Vector2(r.Center.X - 44, r.Y + 96), (int)d * 2 + 1, 8f);

        // popis na dva řádky
        var words = d.Description().Split(' ');
        string line1 = "", line2 = "";
        foreach (var w in words)
        {
            if (line2.Length == 0 && Ui.Measure(line1 + " " + w, 0.72f).X < r.Width - 30) line1 = (line1 + " " + w).Trim();
            else line2 = (line2 + " " + w).Trim();
        }
        Ui.Text(sb, line1, new Vector2(r.Center.X, r.Y + 132), Color.White, 0.72f, Align.Center);
        Ui.Text(sb, line2, new Vector2(r.Center.X, r.Y + 160), Color.White, 0.72f, Align.Center);

        string keeper = _away != null
            ? $"Chytá: {d.KeeperFor(_away).Name}"
            : _quick ? "Týmy a hřiště vylosuje hra" : "Platí pro všechny zápasy poháru";
        Ui.TextFit(sb, keeper, new Vector2(r.Center.X, r.Bottom - 44), Ui.Muted, 0.68f, r.Width - 24, Align.Center);
    }

    private static void ArenaCard(SpriteBatch sb, Rectangle r, ArenaStyle s, bool selected)
    {
        Ui.Panel(sb, r, selected ? new Color(30, 55, 95, 240) : Ui.PanelColor, selected ? Ui.Accent : Color.White * 0.5f);
        if (selected) Ui.Frame(sb, r, Ui.Accent, 3);
        // malý náhled oblohy a trávy
        var preview = new Rectangle(r.X + 14, r.Y + 16, r.Width - 28, 50);
        Ui.Rect(sb, new Rectangle(preview.X, preview.Y, preview.Width, 30), s.SkyTop);
        Ui.Rect(sb, new Rectangle(preview.X, preview.Y + 18, preview.Width, 12), s.SkyBottom);
        Ui.Rect(sb, new Rectangle(preview.X, preview.Y + 30, preview.Width, 20), s.Snow ? s.Surround : s.Grass1);
        Ui.Text(sb, s.Name, new Vector2(r.X + 14, r.Y + 76), Color.White, 0.9f);
        Ui.TextFit(sb, s.Description, new Vector2(r.X + 14, r.Y + 108), Ui.Muted, 0.6f, r.Width - 28);
    }
}
