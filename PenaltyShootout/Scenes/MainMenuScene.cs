using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PenaltyShootout.Core;
using PenaltyShootout.UI;

namespace PenaltyShootout.Scenes;

public sealed class MainMenuScene : Scene
{
    private static readonly (string Title, string Sub)[] Items =
    {
        ("RYCHLÝ ZÁPAS", "Vybereš obtížnost a hraješ - náhodné týmy, 3 penalty"),
        ("POHÁR", "3 zápasy za sebou až do finále"),
        ("VLASTNÍ ZÁPAS", "Vyber si týmy, obtížnost a hřiště"),
        ("JAK HRÁT", "Pravidla za 30 sekund"),
        ("KONEC", "Ukončit hru"),
    };

    private readonly SelectionGrid _menu;
    private bool _help;

    public MainMenuScene(PenaltyGame game) : base(game)
    {
        _menu = new SelectionGrid
        {
            Count = Items.Length,
            RectFor = ItemRect,
            OnMove = game.Audio.Click,
        };
    }

    private static Rectangle ItemRect(int i) => new(Ui.Width / 2 - 210, 250 + i * 78, 420, 66);

    public override void Update(float dt)
    {
        Game.OrbitCamera();

        if (_help)
        {
            if (Input.Back || Input.Action) _help = false;
            return;
        }

        if (Input.Back) { Game.Exit(); return; }

        if (_menu.Update())
        {
            Game.Audio.Click();
            switch (_menu.Selected)
            {
                case 0: Game.Scenes.Change(new SetupScene(Game, cup: false, quick: true)); break;
                case 1: Game.Scenes.Change(new SetupScene(Game, cup: true)); break;
                case 2: Game.Scenes.Change(new SetupScene(Game, cup: false)); break;
                case 3: _help = true; break;
                case 4: Game.Exit(); break;
            }
        }
    }

    public override void Draw(float dt)
    {
        Game.DrawWorld();
        var sb = Game.SpriteBatch;
        Ui.Begin(sb);
        Ui.Fade(sb, Color.Black * 0.35f);

        Ui.Text(sb, "PENALTOVÝ", new Vector2(Ui.Width / 2f, 40), Color.White, 1.1f, Align.Center, title: true);
        Ui.Text(sb, "ROZSTŘEL 3D", new Vector2(Ui.Width / 2f, 112), Ui.Accent, 1.1f, Align.Center, title: true);
        Ui.Text(sb, "Reprezentace, česká liga i okresní přebor", new Vector2(Ui.Width / 2f, 200),
            Color.White * 0.9f, 0.8f, Align.Center);

        for (int i = 0; i < Items.Length; i++)
            Widgets.Button(sb, ItemRect(i), Items[i].Title, i == _menu.Selected, Items[i].Sub);

        Widgets.Hint(sb, "Myš nebo šipky - výběr     Enter / klik - potvrdit     F11 - celá obrazovka");

        if (_help) DrawHelp(sb);
        sb.End();
    }

    /// <summary>Otevře nápovědu (pro ladicí screenshoty).</summary>
    internal MainMenuScene ShowHelp() { _help = true; return this; }

    public static void DrawHelp(SpriteBatch sb)
    {
        Ui.Fade(sb, Color.Black * 0.6f);
        var r = new Rectangle(Ui.Width / 2 - 440, 80, 880, 560);
        Ui.Panel(sb, r, new Color(10, 18, 34, 250));
        Ui.Text(sb, "JAK HRÁT", new Vector2(r.Center.X, r.Y + 18), Ui.Accent, 0.7f, Align.Center, title: true);

        // dvě jednoduché sekce: kopeš / chytáš
        var kick = new Rectangle(r.X + 30, r.Y + 100, r.Width / 2 - 45, 300);
        var keep = new Rectangle(r.Center.X + 15, r.Y + 100, r.Width / 2 - 45, 300);
        Ui.Rect(sb, kick, Color.Black * 0.3f);
        Ui.Rect(sb, keep, Color.Black * 0.3f);

        Ui.Text(sb, "KDYŽ KOPEŠ", new Vector2(kick.X + 20, kick.Y + 14), Ui.Accent, 0.9f);
        string[] k =
        {
            "1. Terč jezdí po bráně.",
            "   Zmáčkni MEZERNÍK (nebo klikni),",
            "   když je tam, kam chceš střílet.",
            "2. Pak se plní síla.",
            "   Zmáčkni znovu v ZELENÉ části.",
            "Tip: míř k tyčím, střed brankář",
            "chytí snáz.",
        };
        for (int i = 0; i < k.Length; i++)
            Ui.Text(sb, k[i], new Vector2(kick.X + 20, kick.Y + 56 + i * 32), i >= 5 ? Ui.Muted : Color.White, 0.78f);

        Ui.Text(sb, "KDYŽ CHYTÁŠ", new Vector2(keep.X + 20, keep.Y + 14), new Color(90, 170, 255), 0.9f);
        string[] g =
        {
            "Hádej, kam soupeř vystřelí:",
            "   šipka VLEVO / NAHORU / VPRAVO",
            "   (nebo klikni na tlačítko).",
            "Sleduj nápovědu, kam se střelec",
            "dívá - většinou tam i kope!",
            "Když nic nezmáčkneš,",
            "brankář chytá sám.",
        };
        for (int i = 0; i < g.Length; i++)
            Ui.Text(sb, g[i], new Vector2(keep.X + 20, keep.Y + 56 + i * 32), i >= 5 ? Ui.Muted : Color.White, 0.78f);

        Ui.Text(sb, "Kdo dá víc gólů, vyhrává. Při remíze se kope dál, dokud někdo nemine.",
            new Vector2(r.Center.X, kick.Bottom + 26), Color.White, 0.8f, Align.Center);
        Ui.Text(sb, "Enter / klik - zpět", new Vector2(r.Center.X, r.Bottom - 40), Ui.Muted, 0.75f, Align.Center);
    }
}
