using Microsoft.Xna.Framework;
using PenaltyShootout.Core;
using PenaltyShootout.Data;
using PenaltyShootout.Gameplay;
using PenaltyShootout.UI;
using PenaltyShootout.World;

namespace PenaltyShootout.Scenes;

/// <summary>
/// Před každou penaltou: kdo z tvého týmu půjde kopat? Nejlepší volný hráč je předvybraný
/// (stačí Enter) a tlačítkem dole lze výběr nechat na hře až do konce zápasu.
/// </summary>
public sealed class KickerSelectScene : Scene
{
    private readonly MatchState _match;
    private readonly SelectionGrid _grid;
    private readonly KeeperController _keeper;
    private readonly Ball _ball = new();
    private readonly Kicker _recommended;

    private int AutoIndex => _match.Home.Kickers.Count;

    public KickerSelectScene(PenaltyGame game, MatchState match) : base(game)
    {
        _match = match;
        _recommended = match.RecommendedKicker();
        _grid = new SelectionGrid
        {
            Count = match.Home.Kickers.Count + 1, // + tlačítko "vybírej za mě"
            Columns = 2,
            RectFor = CardRect,
            IsEnabled = i => i == AutoIndex || !_match.IsUsed(_match.Home.Kickers[i]),
            OnMove = game.Audio.Click,
        };
        _grid.Selected = match.Home.Kickers.IndexOf(_recommended);

        _keeper = new KeeperController(Appearance.ForKeeper(match.AwayKeeper, match.Away));
        _ball.Reset();
    }

    public override void Enter()
    {
        if (Game.World.Style.Arena != _match.Arena)
            Game.SetArena(_match.Arena, _match.Home.Shirt, _match.Away.Shirt);
    }

    private Rectangle CardRect(int i) => i == AutoIndex
        ? new Rectangle(Ui.Width / 2 - 280, 590, 560, 66)
        : new Rectangle(Ui.Width / 2 - 590 + (i % 2) * 600, 150 + (i / 2) * 108, 580, 100);

    public override void Update(float dt)
    {
        var cam = Game.Renderer.Camera;
        cam.Position = new Vector3(2.5f + System.MathF.Sin(Game.Time * 0.3f) * 0.8f, 2.2f, 17.5f);
        cam.Target = new Vector3(0, 1.2f, 0);
        _keeper.Update(dt);

        if (Input.Back)
        {
            Game.Scenes.Change(new MainMenuScene(Game));
            return;
        }

        if (_grid.Update() && _grid.IsEnabled(_grid.Selected))
        {
            Game.Audio.Click();
            if (_grid.Selected == AutoIndex)
            {
                _match.AutoPick = true;
                MatchFlow.NextHomeKick(Game, _match);
                return;
            }
            var kicker = _match.Home.Kickers[_grid.Selected];
            Game.Scenes.Change(new PenaltyScene(Game, _match, true, kicker));
        }
    }

    public override void Draw(float dt)
    {
        Game.DrawWorld(r =>
        {
            _keeper.Model.Draw(r);
            _ball.Draw(r);
        }, r =>
        {
            _keeper.Model.DrawShadow(r);
            _ball.DrawShadow(r);
        });

        var sb = Game.SpriteBatch;
        Ui.Begin(sb);
        Ui.Fade(sb, Color.Black * 0.45f);
        Widgets.Scoreboard(sb, _match);

        Ui.Text(sb, "KDO PŮJDE KOPAT?  Každý hráč kope jen jednou.",
            new Vector2(Ui.Width / 2f, 114), Color.White, 0.85f, Align.Center);

        var team = _match.Home;
        for (int i = 0; i < team.Kickers.Count; i++)
        {
            var k = team.Kickers[i];
            bool used = _match.IsUsed(k);
            Widgets.KickerCard(sb, CardRect(i), k, team, i == _grid.Selected && !used, used, _match.HomeRecordOf(k), k == _recommended);
        }

        Widgets.Button(sb, CardRect(AutoIndex), "VYBÍREJ ZA MĚ", _grid.Selected == AutoIndex,
            "Hra pošle vždy nejlepšího volného hráče - rychlejší hra");

        Widgets.Hint(sb, "Klikni na hráče     Enter - potvrdit     Esc - menu");
        sb.End();
    }
}
