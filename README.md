# Penaltový rozstřel 3D

3D penaltová hra v **MonoGame** (DesktopGL, .NET 9) ve stylu mobilních fotbálků
(low-poly kostičkoví hráči, kamera za exekutorem). Veškerá grafika i zvuky se
generují v kódu – jediné assety jsou dva fonty.

## Spuštění

```bash
dotnet run --project PenaltyShootout
```

Nebo otevři `penalty-shootout.slnx` ve Visual Studiu a spusť projekt `PenaltyShootout`.

## Jak se hraje

**Hlavní menu**

- **Rychlý zápas** – vybereš jen obtížnost a hraje se: náhodné týmy podobné síly, 3 penalty, střelce vybírá hra.
- **Pohár** – vybereš tým a obtížnost, pak hraješ čtvrtfinále → semifinále → finále.
- **Vlastní zápas** – tvůj tým → soupeř → obtížnost → prostředí (stadion den/noc, venkovní, zimní hřiště).

Týmy jsou ve třech záložkách: **Reprezentace**, **Česká liga** (Sparta, Slavia, Plzeň, Baník...)
a **Nižší soutěže** (2. liga až vesnický okresní přebor). Síla týmu = 1–5 kroužků.

**Když kopeš** (2 stisky):
1. Terč krouží po bráně – **mezerník / klik** ho zastaví tam, kam chceš střílet.
2. Ukazatel síly – zastav ho v **zelené** (červená = přes břevno).

Před penaltou vybereš střelce (nejlepší volný je předvybraný, stačí Enter),
nebo zvolíš **Vybírej za mě** a hra to dál dělá sama.

**Když chytáš:** šipky / `A` `W` `D` nebo klik na tlačítko = skok vlevo / střed / vpravo.
Nápověda ukazuje, kam se střelec dívá – většinou tam i kope, ale lepší střelci klamou.

**Obtížnost:** lehká = slabší brankář soupeře a tvůj chytá líp, těžká = jednička soupeře.
Při remíze po základních penaltách následuje **náhlá smrt**. Tip: hodně slabá střela doprostřed nahoru = **Panenka**.

| Klávesa | Akce |
|---|---|
| Mezerník / Enter / levé tlačítko | potvrdit, zastavit ukazatel |
| Šipky / WASD / myš | výběr v menu, skok brankáře |
| Tab / Q / E | přepnutí záložky týmů |
| Esc | zpět / pauza |
| F11 | celá obrazovka |

**Hráči:** *Síla střely* = rychlost míče, *Přesnost* = jak moc míč letí tam, kam míříš (a pomalejší ukazatele).
Reprezentace a Sparta/Slavia/Plzeň mají skutečné hráče (soupisky se mění – můžou být zastaralé),
ostatní české kluby mají většinou vymyšlené hráče (shoda jména se skutečným hráčem je možná).
Soupisky se upravují v `PenaltyShootout/Data/TeamDatabase.cs`.

## Struktura projektu

```
PenaltyShootout/
├─ Program.cs, PenaltyGame.cs   vstupní bod, sdílené služby, vykreslení světa
├─ Core/       scény, vstup, náhoda, procedurální zvuky, ladicí screenshoty
├─ Data/       hráči, brankáři, týmy (TeamDatabase), prostředí, stav zápasu, obtížnost a pohár (Modes)
├─ Gameplay/   pravidla střely a zákroku (ShotResolver), animace střelce a brankáře
├─ Rendering/  vrcholy, sítě, MeshBuilder (kvádry/válce/koule), Renderer3D + kamera
├─ World/      hřiště a branky, stadion/park, postavičky, míč, sníh
├─ Scenes/     Menu → Setup → KickerSelect → Penalty → Result (+ MatchFlow: rychlý zápas, přechody)
├─ UI/         kreslení 2D (Ui), výběrová mřížka, widgety (skóre, karty, vlajky)
└─ Content/    fonty (Arial, Arial Black)
```

Úprava týmů a hodnot hráčů: `PenaltyShootout/Data/TeamDatabase.cs`.
Vyvážení obtížnosti: `PenaltyShootout/Gameplay/ShotResolver.cs` (`SaveChance`, `Spread`, rychlosti ukazatelů).

Ladění: `PenaltyShootout.exe --screenshots <složka>` projde hlavní obrazovky a uloží PNG snímky.
