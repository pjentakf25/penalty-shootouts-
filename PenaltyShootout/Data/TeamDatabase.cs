using System.Collections.Generic;
using Microsoft.Xna.Framework;
using static PenaltyShootout.Data.PlayerPosition;

namespace PenaltyShootout.Data;

/// <summary>
/// Reprezentace, české ligové kluby a nižší soutěže. Hodnoty Razance/Umístění a rating brankářů
/// jsou herní odhady (útočníci kopou penalty lépe než obránci).
/// </summary>
public static class TeamDatabase
{
    public static IReadOnlyList<Team> Teams { get; } = new List<Team>
    {
        new()
        {
            Name = "Česko", Code = "CZE",
            Shirt = new Color(205, 25, 35), Shorts = Color.White, Socks = new Color(205, 25, 35),
            KeeperShirt = new Color(240, 210, 30),
            Flag = new[] { Color.White, new Color(215, 20, 26), new Color(17, 69, 126) }, FlagStyle = FlagStyle.Czech,
            Keepers = { new("Matěj Kovář", 80), new("Jindřich Staněk", 77), new("Antonín Kinský", 72) },
            Kickers =
            {
                new("Patrik Schick", Forward, 88, 86),
                new("Adam Hložek", Forward, 80, 78),
                new("Tomáš Chorý", Forward, 87, 72),
                new("Lukáš Provod", Midfielder, 80, 79),
                new("Pavel Šulc", Midfielder, 76, 81),
                new("Tomáš Souček", Midfielder, 83, 75),
                new("Vladimír Coufal", Defender, 71, 63),
                new("Ladislav Krejčí", Defender, 74, 61),
            },
        },
        new()
        {
            Name = "Španělsko", Code = "ESP",
            Shirt = new Color(190, 18, 32), Shorts = new Color(22, 32, 82), Socks = new Color(22, 32, 82),
            KeeperShirt = new Color(40, 180, 90),
            Flag = new[] { new Color(170, 21, 27), new Color(241, 191, 0), new Color(170, 21, 27) },
            Keepers = { new("Unai Simón", 86), new("David Raya", 85), new("Álex Remiro", 80) },
            Kickers =
            {
                new("Lamine Yamal", Forward, 80, 89),
                new("Mikel Oyarzabal", Forward, 82, 88),
                new("Álvaro Morata", Forward, 85, 82),
                new("Nico Williams", Forward, 83, 79),
                new("Pedri", Midfielder, 74, 86),
                new("Rodri", Midfielder, 85, 85),
                new("Dani Carvajal", Defender, 72, 67),
                new("Aymeric Laporte", Defender, 75, 62),
            },
        },
        new()
        {
            Name = "Francie", Code = "FRA",
            Shirt = new Color(28, 42, 102), Shorts = Color.White, Socks = new Color(200, 30, 45),
            KeeperShirt = new Color(60, 60, 66),
            Flag = new[] { new Color(0, 35, 149), Color.White, new Color(237, 41, 57) }, FlagStyle = FlagStyle.Vertical,
            Keepers = { new("Mike Maignan", 89), new("Brice Samba", 79), new("Lucas Chevalier", 78) },
            Kickers =
            {
                new("Kylian Mbappé", Forward, 93, 91),
                new("Antoine Griezmann", Forward, 82, 92),
                new("Ousmane Dembélé", Forward, 86, 82),
                new("Marcus Thuram", Forward, 85, 79),
                new("Aurélien Tchouaméni", Midfielder, 84, 77),
                new("Adrien Rabiot", Midfielder, 80, 74),
                new("Theo Hernández", Defender, 87, 70),
                new("William Saliba", Defender, 72, 58),
            },
        },
        new()
        {
            Name = "Anglie", Code = "ENG",
            Shirt = new Color(245, 245, 245), Shorts = new Color(20, 30, 75), Socks = new Color(245, 245, 245),
            KeeperShirt = new Color(235, 110, 30),
            Flag = new[] { Color.White, new Color(206, 17, 36) }, FlagStyle = FlagStyle.Cross,
            Keepers = { new("Jordan Pickford", 86), new("Aaron Ramsdale", 79), new("Dean Henderson", 78) },
            Kickers =
            {
                new("Harry Kane", Forward, 94, 93),
                new("Cole Palmer", Midfielder, 83, 92),
                new("Bukayo Saka", Forward, 82, 86),
                new("Jude Bellingham", Midfielder, 85, 84),
                new("Phil Foden", Midfielder, 80, 85),
                new("Declan Rice", Midfielder, 83, 75),
                new("John Stones", Defender, 68, 64),
                new("Harry Maguire", Defender, 76, 58),
            },
        },
        new()
        {
            Name = "Argentina", Code = "ARG",
            Shirt = new Color(120, 185, 235), Shorts = new Color(25, 25, 30), Socks = new Color(25, 25, 30),
            KeeperShirt = new Color(150, 60, 200),
            Flag = new[] { new Color(116, 172, 223), Color.White, new Color(116, 172, 223) },
            Keepers = { new("Emiliano Martínez", 91), new("Gerónimo Rulli", 80), new("Walter Benítez", 77) },
            Kickers =
            {
                new("Lionel Messi", Forward, 84, 95),
                new("Lautaro Martínez", Forward, 88, 86),
                new("Julián Álvarez", Forward, 86, 88),
                new("Alejandro Garnacho", Forward, 84, 76),
                new("Enzo Fernández", Midfielder, 80, 80),
                new("Alexis Mac Allister", Midfielder, 78, 86),
                new("Rodrigo De Paul", Midfielder, 81, 76),
                new("Cristian Romero", Defender, 77, 60),
            },
        },
        new()
        {
            Name = "Portugalsko", Code = "POR",
            Shirt = new Color(155, 18, 38), Shorts = new Color(20, 95, 55), Socks = new Color(155, 18, 38),
            KeeperShirt = new Color(250, 200, 0),
            Flag = new[] { new Color(0, 102, 0), new Color(0, 102, 0), new Color(255, 0, 0), new Color(255, 0, 0), new Color(255, 0, 0) }, FlagStyle = FlagStyle.Vertical,
            Keepers = { new("Diogo Costa", 89), new("José Sá", 80), new("Rui Patrício", 79) },
            Kickers =
            {
                new("Cristiano Ronaldo", Forward, 95, 92),
                new("Bruno Fernandes", Midfielder, 86, 93),
                new("Bernardo Silva", Midfielder, 72, 86),
                new("Rafael Leão", Forward, 87, 76),
                new("João Félix", Forward, 80, 83),
                new("Vitinha", Midfielder, 76, 82),
                new("Rúben Dias", Defender, 75, 60),
                new("Nuno Mendes", Defender, 74, 65),
            },
        },
        new()
        {
            Name = "Německo", Code = "GER",
            Shirt = new Color(245, 245, 245), Shorts = new Color(20, 20, 22), Socks = new Color(245, 245, 245),
            KeeperShirt = new Color(220, 40, 140),
            Flag = new[] { new Color(20, 20, 20), new Color(221, 0, 0), new Color(255, 206, 0) },
            Keepers = { new("Marc-André ter Stegen", 88), new("Oliver Baumann", 79), new("Alexander Nübel", 78) },
            Kickers =
            {
                new("Kai Havertz", Forward, 86, 87),
                new("Florian Wirtz", Midfielder, 82, 88),
                new("Jamal Musiala", Midfielder, 78, 86),
                new("Joshua Kimmich", Midfielder, 80, 88),
                new("İlkay Gündoğan", Midfielder, 78, 88),
                new("Niclas Füllkrug", Forward, 90, 80),
                new("Antonio Rüdiger", Defender, 89, 62),
                new("Jonathan Tah", Defender, 73, 60),
            },
        },
        new()
        {
            Name = "Brazílie", Code = "BRA",
            Shirt = new Color(250, 215, 25), Shorts = new Color(20, 70, 170), Socks = Color.White,
            KeeperShirt = new Color(230, 60, 60),
            Flag = new[] { new Color(0, 155, 58), new Color(254, 223, 0), new Color(0, 39, 118) }, FlagStyle = FlagStyle.Brazil,
            Keepers = { new("Alisson Becker", 90), new("Ederson", 86), new("Bento", 78) },
            Kickers =
            {
                new("Vinícius Júnior", Forward, 86, 80),
                new("Raphinha", Forward, 87, 84),
                new("Rodrygo", Forward, 80, 84),
                new("Neymar", Forward, 82, 93),
                new("Endrick", Forward, 86, 75),
                new("Casemiro", Midfielder, 85, 77),
                new("Marquinhos", Defender, 72, 66),
                new("Gabriel Magalhães", Defender, 81, 58),
            },
        },
        new()
        {
            Name = "Gibraltar", Code = "GIB",
            Shirt = new Color(240, 240, 240), Shorts = new Color(200, 20, 40), Socks = new Color(200, 20, 40),
            KeeperShirt = new Color(45, 45, 50),
            Flag = new[] { Color.White, Color.White, new Color(218, 0, 12) },
            Keepers = { new("Dayle Coleing", 58), new("Jaylan Hankins", 52), new("Bradley Banda", 47) },
            Kickers =
            {
                new("Liam Walker", Midfielder, 66, 68),
                new("Tjay De Barr", Forward, 64, 60),
                new("Lee Casciaro", Forward, 60, 62),
                new("Liam Jessop", Forward, 58, 54),
                new("Ayoub El Hmidi", Midfielder, 57, 55),
                new("Graeme Torrilla", Midfielder, 56, 57),
                new("Roy Chipolina", Defender, 58, 52),
                new("Joseph Chipolina", Defender, 55, 50),
            },
        },

        // ===================================================== ČESKÁ LIGA
        // Sparta, Slavia a Plzeň: skuteční hráči (soupisky se mění – uprav podle aktuální sezóny).
        // Ostatní kluby: hráči jsou většinou vymyšlení (shoda se skutečným hráčem je možná, ale náhodná).
        Club("AC Sparta Praha", "SPA", "Letná, rekordman ligy", TeamCategory.CzechLeague,
            new Color(140, 20, 40), Color.White, new Color(140, 20, 40), new Color(30, 160, 200),
            new[] { new Color(200, 25, 40), new Color(250, 205, 0), new Color(20, 50, 140) }, FlagStyle.Vertical,
            new Goalkeeper[] { new("Peter Vindahl", 78), new("Jakub Surovčík", 70) },
            new Kicker[]
            {
                new("Jan Kuchta", Forward, 85, 76),
                new("Lukáš Haraslín", Forward, 80, 82),
                new("Veljko Birmančević", Forward, 78, 83),
                new("Kaan Kairinen", Midfielder, 76, 79),
                new("Lukáš Sadílek", Midfielder, 77, 75),
                new("Ángelo Preciado", Defender, 74, 66),
                new("Jaroslav Zelený", Defender, 75, 68),
                new("Asger Sørensen", Defender, 72, 60),
            }),
        Club("SK Slavia Praha", "SLA", "Eden, sešívaní", TeamCategory.CzechLeague,
            Color.White, new Color(200, 20, 35), new Color(200, 20, 35), new Color(40, 40, 46),
            new[] { Color.White, new Color(205, 20, 35) }, FlagStyle.Vertical,
            new Goalkeeper[] { new("Jindřich Staněk", 79), new("Jakub Markovič", 72) },
            new Kicker[]
            {
                new("Tomáš Chorý", Forward, 87, 74),
                new("Mojmír Chytil", Forward, 80, 78),
                new("Lukáš Provod", Midfielder, 80, 80),
                new("Christos Zafeiris", Midfielder, 76, 80),
                new("Vasil Kušej", Forward, 78, 76),
                new("David Douděra", Defender, 76, 70),
                new("Tomáš Holeš", Defender, 74, 64),
                new("Jan Bořil", Defender, 72, 66),
            }),
        Club("FC Viktoria Plzeň", "PLZ", "Viktorka, Doosan Arena", TeamCategory.CzechLeague,
            new Color(200, 30, 45), new Color(25, 45, 120), new Color(25, 45, 120), new Color(250, 200, 30),
            new[] { new Color(25, 45, 130), new Color(205, 30, 45), new Color(25, 45, 130), new Color(205, 30, 45) }, FlagStyle.Vertical,
            new Goalkeeper[] { new("Martin Jedlička", 76), new("Florian Wiegele", 72) },
            new Kicker[]
            {
                new("Rafiu Durosinmi", Forward, 84, 74),
                new("Matěj Vydra", Forward, 78, 82),
                new("Prince Adu", Forward, 80, 72),
                new("Lukáš Červ", Midfielder, 76, 78),
                new("Tomáš Ladra", Midfielder, 74, 76),
                new("Cheick Souaré", Midfielder, 77, 70),
                new("Václav Jemelka", Defender, 74, 62),
                new("Svetozar Marković", Defender, 73, 60),
            }),
        Club("FC Baník Ostrava", "OVA", "Bazaly, chachaři", TeamCategory.CzechLeague,
            new Color(25, 85, 175), Color.White, new Color(25, 85, 175), new Color(240, 120, 30),
            new[] { Color.White, new Color(25, 85, 175) }, FlagStyle.Horizontal,
            new Goalkeeper[] { new("Radim Kostelný", 74), new("Ondřej Fiala", 66) },
            new Kicker[]
            {
                new("Marek Holub", Forward, 82, 74),
                new("Daniel Kratochvíl", Forward, 77, 76),
                new("Jiří Pospíšil", Midfielder, 74, 77),
                new("Tomáš Bednář", Midfielder, 76, 70),
                new("Lukáš Šimek", Midfielder, 72, 72),
                new("Petr Vacula", Defender, 73, 62),
                new("Jakub Hanák", Defender, 70, 60),
            }),
        Club("Bohemians Praha 1905", "BOH", "Ďolíček, klokani", TeamCategory.CzechLeague,
            new Color(30, 140, 70), Color.White, new Color(30, 140, 70), new Color(250, 200, 30),
            new[] { new Color(30, 140, 70), Color.White, new Color(30, 140, 70), Color.White }, FlagStyle.Vertical,
            new Goalkeeper[] { new("Michal Reichl", 71), new("Vojtěch Bureš", 64) },
            new Kicker[]
            {
                new("Filip Nováček", Forward, 78, 72),
                new("Adam Kučera", Forward, 75, 74),
                new("Ondřej Matějka", Midfielder, 72, 75),
                new("Jan Hrubý", Midfielder, 74, 70),
                new("Martin Sýkora", Midfielder, 70, 71),
                new("Vít Zeman", Defender, 72, 60),
            }),
        Club("SK Sigma Olomouc", "SIG", "Andrův stadion", TeamCategory.CzechLeague,
            new Color(20, 60, 150), Color.White, new Color(20, 60, 150), new Color(230, 60, 60),
            new[] { new Color(20, 60, 150), Color.White, new Color(20, 60, 150) }, FlagStyle.Horizontal,
            new Goalkeeper[] { new("Jan Koudelka", 72), new("Matúš Hrnčiar", 65) },
            new Kicker[]
            {
                new("Patrik Vrba", Forward, 79, 73),
                new("Roman Hájek", Forward, 76, 74),
                new("Michal Zbořil", Midfielder, 72, 76),
                new("Jakub Dvořák", Midfielder, 73, 71),
                new("Šimon Lang", Midfielder, 71, 72),
                new("David Tichý", Defender, 72, 61),
            }),
        Club("FC Slovan Liberec", "LIB", "U Nisy, Ještěd za zády", TeamCategory.CzechLeague,
            Color.White, new Color(25, 45, 125), Color.White, new Color(40, 180, 90),
            new[] { Color.White, new Color(25, 45, 125) }, FlagStyle.Vertical,
            new Goalkeeper[] { new("Tomáš Čermák", 72), new("Lukáš Dušek", 64) },
            new Kicker[]
            {
                new("Matyáš Kozel", Forward, 78, 74),
                new("Vojtěch Pavlík", Forward, 77, 71),
                new("Josef Kubát", Midfielder, 73, 76),
                new("Daniel Mareš", Midfielder, 74, 70),
                new("Radek Štěpánek", Midfielder, 70, 72),
                new("Antonín Brož", Defender, 71, 59),
            }),
        Club("FK Mladá Boleslav", "MBL", "Město aut", TeamCategory.CzechLeague,
            new Color(45, 95, 195), Color.White, Color.White, new Color(240, 200, 30),
            new[] { new Color(45, 95, 195), Color.White, new Color(45, 95, 195) }, FlagStyle.Vertical,
            new Goalkeeper[] { new("Viktor Polák", 70), new("Jan Šafránek", 63) },
            new Kicker[]
            {
                new("Ladislav Krátký", Forward, 79, 71),
                new("Ondřej Svoboda", Forward, 74, 74),
                new("Marek Vávra", Midfielder, 73, 74),
                new("Jiří Hronek", Midfielder, 72, 70),
                new("Adam Pech", Midfielder, 70, 70),
                new("Michal Krejza", Defender, 71, 58),
            }),
        Club("FC Hradec Králové", "HKR", "Votroci, Malšovice", TeamCategory.CzechLeague,
            new Color(28, 28, 32), Color.White, new Color(28, 28, 32), new Color(250, 200, 30),
            new[] { Color.White, new Color(28, 28, 32), Color.White, new Color(28, 28, 32) }, FlagStyle.Vertical,
            new Goalkeeper[] { new("Pavel Jiráček", 71), new("Dominik Vaněk", 63) },
            new Kicker[]
            {
                new("Tadeáš Kovář", Forward, 77, 72),
                new("Jakub Prokop", Forward, 75, 71),
                new("Filip Rambousek", Midfielder, 71, 74),
                new("Matěj Šulc", Midfielder, 72, 70),
                new("Václav Novotný", Midfielder, 69, 71),
                new("Robert Dušek", Defender, 72, 58),
            }),
        Club("FK Jablonec", "JAB", "Střelnice, bižuterie", TeamCategory.CzechLeague,
            new Color(20, 130, 60), new Color(25, 25, 28), new Color(20, 130, 60), new Color(240, 140, 30),
            new[] { new Color(20, 130, 60), new Color(25, 25, 28) }, FlagStyle.Horizontal,
            new Goalkeeper[] { new("Jan Hanzl", 73), new("Petr Kříž", 62) },
            new Kicker[]
            {
                new("Martin Beneš", Forward, 77, 73),
                new("Jaroslav Havlíček", Forward, 75, 70),
                new("Tomáš Rychlý", Midfielder, 72, 74),
                new("Lukáš Čech", Midfielder, 71, 71),
                new("Oldřich Kalina", Midfielder, 70, 69),
                new("Pavel Bartoš", Defender, 70, 58),
            }),
        Club("FK Teplice", "TEP", "Stínadla, sklaři", TeamCategory.CzechLeague,
            new Color(245, 200, 30), new Color(25, 55, 140), new Color(245, 200, 30), new Color(60, 60, 66),
            new[] { new Color(245, 200, 30), new Color(25, 55, 140) }, FlagStyle.Horizontal,
            new Goalkeeper[] { new("Richard Lukeš", 70), new("Tomáš Grim", 64) },
            new Kicker[]
            {
                new("Robert Fiala", Forward, 76, 71),
                new("Jan Vondra", Forward, 74, 70),
                new("Karel Pokorný", Midfielder, 70, 73),
                new("Štěpán Kolář", Midfielder, 71, 69),
                new("Aleš Moravec", Midfielder, 68, 70),
                new("Denis Kraus", Defender, 70, 57),
            }),
        Club("1. FC Slovácko", "SLO", "Uherské Hradiště", TeamCategory.CzechLeague,
            new Color(70, 130, 210), Color.White, new Color(70, 130, 210), new Color(230, 60, 60),
            new[] { new Color(70, 130, 210), Color.White }, FlagStyle.Horizontal,
            new Goalkeeper[] { new("Milan Hejda", 71), new("Filip Navrátil", 62) },
            new Kicker[]
            {
                new("Vlastimil Dančák", Forward, 77, 70),
                new("Petr Tomek", Forward, 74, 71),
                new("Marek Havel", Midfielder, 72, 74),
                new("Jiří Kubala", Midfielder, 71, 70),
                new("Zdeněk Machala", Midfielder, 69, 69),
                new("Libor Hofmann", Defender, 71, 57),
            }),

        // ================================================== NIŽŠÍ SOUTĚŽE
        // Většinou vymyšlení hráči – od 2. ligy až po vesnický okresní přebor.
        Club("FC Zbrojovka Brno", "BRN", "2. liga, Srbská", TeamCategory.CzechLower,
            new Color(210, 30, 40), Color.White, new Color(210, 30, 40), new Color(40, 40, 46),
            new[] { new Color(210, 30, 40), Color.White }, FlagStyle.Vertical,
            new Goalkeeper[] { new("Martin Bernát", 66), new("Lukáš Strnad", 58) },
            new Kicker[]
            {
                new("Jakub Řehák", Forward, 74, 70),
                new("Ondřej Lacina", Forward, 70, 68),
                new("Michal Sedlák", Midfielder, 67, 70),
                new("Pavel Křivánek", Midfielder, 68, 66),
                new("Tomáš Blecha", Midfielder, 65, 67),
                new("Josef Hladík", Defender, 66, 55),
            }),
        Club("FK Viktoria Žižkov", "ZIZ", "2. liga, Žižkov", TeamCategory.CzechLower,
            Color.White, new Color(205, 30, 40), new Color(205, 30, 40), new Color(30, 140, 70),
            new[] { new Color(205, 30, 40), Color.White, new Color(205, 30, 40) }, FlagStyle.Horizontal,
            new Goalkeeper[] { new("Lubomír Vlk", 63), new("Jan Pivoňka", 56) },
            new Kicker[]
            {
                new("Viktor Kocourek", Forward, 71, 67),
                new("Jaromír Bárta", Forward, 68, 66),
                new("Kamil Holeček", Midfielder, 65, 68),
                new("Dušan Polák", Midfielder, 66, 64),
                new("Pavel Malý", Midfielder, 63, 65),
                new("Zbyněk Šťastný", Defender, 65, 53),
            }),
        Club("FC Vysočina Jihlava", "JIH", "2. liga, Vysočina", TeamCategory.CzechLower,
            new Color(240, 205, 40), new Color(25, 60, 150), new Color(25, 60, 150), new Color(60, 60, 66),
            new[] { new Color(240, 205, 40), new Color(25, 60, 150) }, FlagStyle.Vertical,
            new Goalkeeper[] { new("Oldřich Hlaváček", 62), new("Marian Toman", 55) },
            new Kicker[]
            {
                new("Patrik Dlouhý", Forward, 70, 66),
                new("Lukáš Skála", Forward, 67, 67),
                new("Hynek Bartoň", Midfielder, 64, 67),
                new("René Vojtek", Midfielder, 65, 63),
                new("Jiří Klíma", Midfielder, 62, 64),
                new("Antonín Šafář", Defender, 64, 52),
            }),
        Club("FK Dukla Praha", "DUK", "Juliska, vojáci", TeamCategory.CzechLower,
            new Color(165, 20, 45), new Color(245, 200, 30), new Color(165, 20, 45), new Color(40, 140, 200),
            new[] { new Color(245, 200, 30), new Color(165, 20, 45) }, FlagStyle.Horizontal,
            new Goalkeeper[] { new("Filip Rada", 65), new("Ivo Kubiš", 57) },
            new Kicker[]
            {
                new("Štěpán Hloušek", Forward, 72, 68),
                new("Milan Doležal", Forward, 69, 67),
                new("Adam Jirásek", Midfielder, 66, 69),
                new("Bohumil Vlach", Midfielder, 67, 64),
                new("Ludvík Kalous", Midfielder, 64, 66),
                new("Jaroslav Mašek", Defender, 66, 54),
            }),
        Club("FC MAS Táborsko", "TAB", "2. liga, Sezimovo Ústí", TeamCategory.CzechLower,
            new Color(40, 60, 140), Color.White, new Color(40, 60, 140), new Color(240, 120, 30),
            new[] { new Color(40, 60, 140), Color.White, new Color(40, 60, 140) }, FlagStyle.Horizontal,
            new Goalkeeper[] { new("Vojtěch Málek", 61), new("Rostislav Hora", 54) },
            new Kicker[]
            {
                new("Matouš Brabec", Forward, 69, 65),
                new("Kryštof Bureš", Forward, 66, 65),
                new("Leoš Pecha", Midfielder, 63, 66),
                new("Bořek Musil", Midfielder, 64, 62),
                new("Vilém Ryba", Midfielder, 61, 63),
                new("Svatopluk Vrána", Defender, 63, 51),
            }),
        Club("SK Líšeň", "LIS", "2. liga, Brno-Líšeň", TeamCategory.CzechLower,
            new Color(240, 130, 30), new Color(25, 25, 28), new Color(240, 130, 30), new Color(30, 120, 200),
            new[] { new Color(240, 130, 30), new Color(25, 25, 28) }, FlagStyle.Horizontal,
            new Goalkeeper[] { new("Erik Holub", 60), new("Dalibor Kos", 53) },
            new Kicker[]
            {
                new("Radovan Fuchs", Forward, 68, 64),
                new("Eduard Šebek", Forward, 65, 64),
                new("Igor Navrátil", Midfielder, 62, 65),
                new("Kamil Zedník", Midfielder, 63, 61),
                new("Bedřich Toman", Midfielder, 60, 62),
                new("Arnošt Vítek", Defender, 62, 50),
            }),
        Club("TJ Sokol Dolní Lhota", "DLH", "Okresní přebor, u hospody", TeamCategory.CzechLower,
            new Color(60, 160, 60), Color.White, new Color(60, 160, 60), new Color(230, 60, 60),
            new[] { new Color(60, 160, 60), new Color(245, 215, 40) }, FlagStyle.Horizontal,
            new Goalkeeper[] { new("Franta Vopička", 52), new("Pepa Kalina", 46) },
            new Kicker[]
            {
                new("Honza Novák", Forward, 64, 58),
                new("Karel \"Kanón\" Dvořák", Forward, 72, 48),
                new("Mirek Procházka", Midfielder, 58, 60),
                new("Láďa Beneš", Midfielder, 56, 56),
                new("Standa Horák", Midfielder, 55, 57),
                new("Venca Kučera", Defender, 60, 46),
            }),
        Club("TJ Slavoj Horní Bukovina", "HBU", "Okresní přebor, pod lesem", TeamCategory.CzechLower,
            new Color(110, 50, 150), Color.White, new Color(110, 50, 150), new Color(245, 200, 30),
            new[] { new Color(110, 50, 150), Color.White }, FlagStyle.Vertical,
            new Goalkeeper[] { new("Lojza Hrubeš", 50), new("Tonda Říha", 45) },
            new Kicker[]
            {
                new("Pavel Šindelář", Forward, 62, 57),
                new("Vašek Kohout", Forward, 60, 55),
                new("Zdeněk Bláha", Midfielder, 56, 58),
                new("Jirka Mach", Midfielder, 55, 54),
                new("Ruda Kříž", Midfielder, 53, 55),
                new("Bohouš Pešek", Defender, 58, 45),
            }),
    };

    private static Team Club(string name, string code, string note, TeamCategory category,
        Color shirt, Color shorts, Color socks, Color keeperShirt, Color[] flag, FlagStyle style,
        Goalkeeper[] keepers, Kicker[] kickers)
    {
        var t = new Team
        {
            Name = name, Code = code, Note = note, Category = category,
            Shirt = shirt, Shorts = shorts, Socks = socks, KeeperShirt = keeperShirt,
            Flag = flag, FlagStyle = style,
        };
        t.Keepers.AddRange(keepers);
        t.Kickers.AddRange(kickers);
        return t;
    }

    public static List<Team> InCategory(TeamCategory c)
    {
        var list = new List<Team>();
        foreach (var t in Teams) if (t.Category == c) list.Add(t);
        return list;
    }
}
