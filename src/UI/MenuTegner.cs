public static class MenuTegner
{
    public static void VisKommandoMenu()
    {
        Console.Clear();
        Console.WriteLine(
            $"""
            ┌──────────────────── [Hjælp] ────────────────────┐ ┌─── [Symboler] ───┐
            │ WASD, Piletaster ______________ Bevæg spilleren │ │ & = Dig          │
            │ E, Enter ____________________ Interager med NPC │ │ # = Indgang      │
            │ M ________________________________ Åben minimap │ │ ¤ = Genstand     │
            │ I _________________________________ Åben rygsæk │ │ % = Objekt       │
            │ O ________________________________ Åben opgaver │ │ @ = NPC          │
            │ H _____________________________ Åben hjælpemenu │ └──────────────────┘
            │ R _____________________________ Skjul hjælpebar │
            │ Q, Esc _________________________ Forlad spillet │
            ├─────────────────────────────────────────────────┤
            │ Tryk på en valgfri knap for at fortsætte...     │
            └─────────────────────────────────────────────────┘
            """
        );
    }

    /// <summary>
    /// Viser spillerens inventory/rygsæks indhold ved at trykke på I-knappen.
    /// </summary>
    public static void VisRygsækMenu(Spiller spiller)
    {
        IReadOnlyList<Genstand> genstande = spiller.HentRygsækIndhold();

        if (genstande.Count == 0)
        {
            Console.Clear();
            Console.WriteLine(
                """
                ┌──────────────────── [Rygsæk] ────────────────────┐
                │                                                  │
                │                 Rygsækken er tom                 │
                │                                                  │
                ├──────────────────────────────────────────────────┤
                │ [Esc] Tilbage                                    │
                └──────────────────────────────────────────────────┘
                """
            );
            while (Console.ReadKey(true).Key != ConsoleKey.Escape) { }
            return;
        }

        int valgtGenstandIndex = 0;
        bool iHandlingsMenu = false;
        int valgtHandlingIndex = 0;
        string? feedbackTekst = null;

        while (true)
        {
            Console.Clear();
            Genstand valgtGenstand = genstande[valgtGenstandIndex];

            List<string> handlinger = new();
            if (valgtGenstand.KanAktiveres)
            {
                handlinger.Add(valgtGenstand.HandlingsTekst!);
            }
            handlinger.Add("Inspicer");
            handlinger.Add("Annuler");

            if (valgtHandlingIndex >= handlinger.Count)
            {
                valgtHandlingIndex = 0;
            }

            int højreBredde = iHandlingsMenu
                ? handlinger.Max(h => h.Length) + 6
                : 0;
            string højreTop = iHandlingsMenu ? $" ┌{new string('─', højreBredde)}┐" : "";
            string højreBund = iHandlingsMenu ? $" └{new string('─', højreBredde)}┘" : "";

            Console.WriteLine($"┌──────────────────── [Rygsæk] ────────────────────┐{højreTop}");

            int antalRækker = iHandlingsMenu
                ? Math.Max(genstande.Count, handlinger.Count)
                : genstande.Count;

            for (int række = 0; række < antalRækker; række++)
            {
                if (række < genstande.Count)
                {
                    Genstand genstand = genstande[række];
                    bool erValgt = række == valgtGenstandIndex;

                    Console.Write("│ ");
                    if (erValgt && iHandlingsMenu)
                    {
                        Console.BackgroundColor = ConsoleColor.DarkGray;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.Write($"  {genstand.Navn}".PadRight(48));
                        Console.ResetColor();
                    }
                    else
                    {
                        string pil = erValgt ? ">" : " ";
                        Console.Write($"{pil} {genstand.Navn}".PadRight(48));
                    }
                    Console.Write(" │");
                }
                else if (række == genstande.Count)
                {
                    Console.Write("├──────────────────────────────────────────────────┤");
                }
                else if (række == genstande.Count + 1)
                {
                    Console.Write("│ [Esc] Tilbage   [Enter] Vælg                     │");
                }
                else if (række == genstande.Count + 2)
                {
                    Console.Write("└──────────────────────────────────────────────────┘");
                }
                else
                {
                    Console.Write(new string(' ', 52));
                }

                if (iHandlingsMenu)
                {
                    if (række < handlinger.Count)
                    {
                        string højrePil = række == valgtHandlingIndex ? ">" : " ";
                        string højreTekst = $" {højrePil} {handlinger[række]}".PadRight(højreBredde);
                        Console.Write($" │{højreTekst}│");
                    }
                    else if (række == handlinger.Count)
                    {
                        Console.Write(højreBund);
                    }
                }

                Console.WriteLine();
            }

            if (antalRækker <= genstande.Count)
            {
                string bundEfter = (iHandlingsMenu && antalRækker == handlinger.Count) ? højreBund : "";
                Console.WriteLine($"├──────────────────────────────────────────────────┤{bundEfter}");
                Console.WriteLine("│ [Esc] Tilbage   [Enter] Vælg                     │");
                Console.WriteLine("└──────────────────────────────────────────────────┘");
            }
            else if (antalRækker == genstande.Count + 1)
            {
                Console.WriteLine("│ [Esc] Tilbage   [Enter] Vælg                     │");
                Console.WriteLine("└──────────────────────────────────────────────────┘");
            }
            else if (antalRækker == genstande.Count + 2)
            {
                Console.WriteLine("└──────────────────────────────────────────────────┘");
            }

            if (feedbackTekst != null)
            {
                Console.WriteLine();
                TypeWriter.PrintLine(feedbackTekst);
                feedbackTekst = null;
            }

            ConsoleKey tast = Console.ReadKey(true).Key;
            if (!iHandlingsMenu)
            {
                switch (tast)
                {
                    case ConsoleKey.UpArrow:
                    case ConsoleKey.W:
                        valgtGenstandIndex = (valgtGenstandIndex - 1 + genstande.Count) % genstande.Count;
                        break;
                    case ConsoleKey.DownArrow:
                    case ConsoleKey.S:
                        valgtGenstandIndex = (valgtGenstandIndex + 1) % genstande.Count;
                        break;
                    case ConsoleKey.Enter:
                    case ConsoleKey.E:
                        iHandlingsMenu = true;
                        valgtHandlingIndex = 0;
                        break;
                    case ConsoleKey.Escape:
                    case ConsoleKey.I:
                        return;
                }
            }
            else
            {
                switch (tast)
                {
                    case ConsoleKey.UpArrow:
                    case ConsoleKey.W:
                        valgtHandlingIndex = (valgtHandlingIndex - 1 + handlinger.Count) % handlinger.Count;
                        break;
                    case ConsoleKey.DownArrow:
                    case ConsoleKey.S:
                        valgtHandlingIndex = (valgtHandlingIndex + 1) % handlinger.Count;
                        break;
                    case ConsoleKey.Escape:
                        iHandlingsMenu = false;
                        break;
                    case ConsoleKey.Enter:
                    case ConsoleKey.E:
                        string valgtHandling = handlinger[valgtHandlingIndex];
                        if (valgtHandling == "Annuler")
                        {
                            iHandlingsMenu = false;
                        }
                        else if (valgtHandling == "Inspicer")
                        {
                            feedbackTekst = valgtGenstand.Beskrivelse;
                        }
                        else if (valgtHandling == valgtGenstand.HandlingsTekst)
                        {
                            valgtGenstand.Aktiver();
                            feedbackTekst = valgtGenstand.AktiveretBesked ?? "Aktiveret!";
                            valgtHandlingIndex = 0;
                        }
                        break;
                }
            }
        }
    }

    /// <summary>
    /// TODO: Overvej at forbedre strukturen?
    /// </summary>
    public static void VisNPCDialogMenu(string npcNavn, Replik[] replikker)
    {
        for (int i = 0; i < replikker.Length; i++)
        {
            Console.Clear();
            Replik replik = replikker[i];
            (string linje1, string linje2, string linje3) = HentFølelsePortræt(replik.Følelse);

            // Bygger top-linjen
            // Sørger også for at vi har en dynamisk tæller (1/2)
            string tæller = $"({i + 1}/{replikker.Length})";
            int topStregLængde = 52 - tæller.Length - 4; // 52 er bredden på højre boks
            string topStreg = new string('─', topStregLængde);

            // Gør at NPC-navnet står centralt
            int venstrePad = (13 - npcNavn.Length) / 2;
            string centreretNavn = npcNavn.PadLeft(venstrePad + npcNavn.Length).PadRight(13);

            string knapTekst = (i == replikker.Length - 1)
                ? "[Enter] Afslut"
                : "[Enter] Næste";

            Console.WriteLine($"┌─────────────┬{topStreg} {tæller} ──┐");
            Console.WriteLine($"│{linje1}│                                                    │");
            Console.WriteLine($"│{linje2}│                                                    │");
            Console.WriteLine($"│{linje3}│                                                    │");
            Console.WriteLine($"├─────────────┤                                                    │");
            Console.WriteLine($"│{centreretNavn}│ {knapTekst,50} │");
            Console.WriteLine($"└─────────────┴────────────────────────────────────────────────────┘");

            // Her opdeller vi replikken i linjer på maks 48 tegn (52 - 4) og skriver dem inde i boksen med TypeWriter
            List<string> tekstLinjer = OpdelTekstILinjer(replik.Tekst, maxBredde: 48);
            int normalHastighed = TypeWriter.Hastighed;

            for (int linjeIndex = 0; linjeIndex < tekstLinjer.Count; linjeIndex++)
            {
                Console.SetCursorPosition(16, 2 + linjeIndex);
                bool blevSkippet = TypeWriter.PrintLine(tekstLinjer[linjeIndex]);

                if (blevSkippet)
                {
                    TypeWriter.Hastighed = 0;
                }
            }

            TypeWriter.Hastighed = normalHastighed;

            // Flytter cursoren ned under boksen og vent på Enter
            Console.SetCursorPosition(0, 8);
            while (Console.ReadKey(true).Key != ConsoleKey.Enter) { }
        }
    }

    private static (string, string, string) HentFølelsePortræt(Følelse følelse)
    {
        return følelse switch
        {
            Følelse.Glad => (
                "   ^     ^   ",
                "   o     o   ",
                "   └─────┘   "
            ),
            Følelse.Neutral => (
                "             ",
                "   o     o   ",
                "    ─────    "
            ),
            Følelse.Smirk => (
                "             ",
                "   —     o   ",
                "    ─────┘   "
            ),
            Følelse.KedAfDet => (
                "   ,     ,   ",
                "   o     o   ",
                "   ┌─────┐   "
            ),
            Følelse.Tåre => (
                "   ,     ,   ",
                "   o,   ,o   ",
                "    ─────    "
            ),
            Følelse.Græder => (
                "   ,     ,   ",
                "   >,   ,<   ",
                "   ┌─────┐   "
            ),
            Følelse.Sur => (
                @"   \     /   ",
                "   o     o   ",
                "    ─────    "
            ),
            Følelse.MegetSur => (
                @"   \     /   ",
                "   o     o   ",
                "   ┌─────┐   "
            ),
            Følelse.Overrasket => (
                "   ^     ^   ",
                "   O     O   ",
                "    ┌───┐    "
            ),
            Følelse.Træt => (
                "             ",
                "   —     —   ",
                "    ─────    "
            ),
            _ => (
                "             ",
                "   o     o   ",
                "    ─────    "
            )
        };
    }

    /// <summary>
    /// Bryder automatisk en lang replik op i flere linjer ved mellemrum, så den ikke går gennem højre kant.
    /// </summary>
    private static List<string> OpdelTekstILinjer(string tekst, int maxBredde)
    {
        List<string> linjer = new();
        string[] ord = tekst.Split(' ');
        string nuværendeLinje = "";

        for (int i = 0; i < ord.Length; i++)
        {
            string etOrd = ord[i];
            if ((nuværendeLinje + etOrd).Length > maxBredde)
            {
                linjer.Add(nuværendeLinje.TrimEnd());
                nuværendeLinje = "";
            }
            nuværendeLinje += etOrd + " ";
        }

        if (!string.IsNullOrWhiteSpace(nuværendeLinje))
        {
            linjer.Add(nuværendeLinje.TrimEnd());
        }

        return linjer;
    }

    public static void VisKortMenu(SpilStyrer spilStyrer, Verden verden)
    {
        Console.Clear();
        LokationType?[,] kortLayout =
        {
            { null,   null,                      null,                        LokationType.Kontor,     null,                    null },
            { null,   null,                      LokationType.Elgiganten,     LokationType.NørreGade,  LokationType.ZehrasHjem, null },
            { null,   LokationType.LuciusHjem,   LokationType.VesterGade,     LokationType.Centrum,    LokationType.ØsterGade,  LokationType.HaraldNyborg },
            { null,   null,                      LokationType.ParkingsPlads,  LokationType.SønderGade, LokationType.IvanasHjem, null },
            { null,   null,                      null,                        LokationType.Park,       null,                    null },
        };

        int rækker = kortLayout.GetLength(0);
        int søjler = kortLayout.GetLength(1);
        const string tomBoks = "                 ";
        const ConsoleColor aktivFarve = ConsoleColor.Green;

        for (int i = 0; i < rækker; i++)
        {
            for (int j = 0; j < søjler; j++)
            {
                LokationType? type = kortLayout[i, j];
                if (type != null)
                {
                    bool erHer = type == spilStyrer.NuværendeLokation.Type;
                    bool erLåst = verden.HentLokation(type.Value).ErLåst;
                    ConsoleColor farve = erHer ? aktivFarve : erLåst ? ConsoleColor.DarkGray : ConsoleColor.White;
                    Color.Write("┌───────────────┐", farve);
                }
                else
                {
                    Console.Write(tomBoks);
                }

                if (j < søjler - 1)
                {
                    Console.Write("  ");
                }
            }
            Console.WriteLine();

            for (int j = 0; j < søjler; j++)
            {
                LokationType? type = kortLayout[i, j];

                if (type != null)
                {
                    Lokation lok = verden.HentLokation(type.Value);
                    string visningsNavn = FormaterLokationsNavn(type.Value);
                    bool erHer = type == spilStyrer.NuværendeLokation.Type;
                    bool erLåst = lok.ErLåst;
                    ConsoleColor farve = erHer ? aktivFarve : erLåst ? ConsoleColor.DarkGray : ConsoleColor.White;
                    Color.Write($"│ {visningsNavn.PadRight(13)} │", farve);

                    if (j < søjler - 1)
                    {
                        bool harØstUdgang = lok.HentUdgang(Retning.Øst) != null;
                        Console.Write(harØstUdgang ? "──" : "  ");
                    }
                }
                else
                {
                    Console.Write(tomBoks);
                    if (j < søjler - 1)
                    {
                        Console.Write("  ");
                    }
                }
            }
            Console.WriteLine();

            for (int j = 0; j < søjler; j++)
            {
                LokationType? type = kortLayout[i, j];
                if (type != null)
                {
                    bool erHer = type == spilStyrer.NuværendeLokation.Type;
                    bool erLåst = verden.HentLokation(type.Value).ErLåst;
                    ConsoleColor farve = erHer ? aktivFarve : erLåst ? ConsoleColor.DarkGray : ConsoleColor.White;
                    Color.Write("└───────────────┘", farve);
                }
                else
                {
                    Console.Write(tomBoks);
                }

                if (j < søjler - 1)
                {
                    Console.Write("  ");
                }
            }
            Console.WriteLine();

            if (i < rækker - 1)
            {
                for (int j = 0; j < søjler; j++)
                {
                    LokationType? type = kortLayout[i, j];
                    bool harSydUdgang = type != null && verden.HentLokation(type.Value).HentUdgang(Retning.Syd) != null;

                    Console.Write(harSydUdgang ? "        │        " : tomBoks);
                    if (j < søjler - 1)
                    {
                        Console.Write("  ");
                    }
                }
                Console.WriteLine();
            }
        }

        Console.Write("\nDu er her: ");
        Color.WriteLine($"■ {FormaterLokationsNavn(spilStyrer.NuværendeLokation.Type)}", aktivFarve);
        Console.WriteLine("Tryk på en valgfri tast for at vende tilbage...");
    }

    private static string FormaterLokationsNavn(LokationType type) => type switch
    {
        LokationType.NørreGade => "Nørregade",
        LokationType.VesterGade => "Vestergade",
        LokationType.ØsterGade => "Østergade",
        LokationType.SønderGade => "Søndergade",
        LokationType.ZehrasHjem => "Zehras Hjem",
        LokationType.LuciusHjem => "Lucius Hjem",
        LokationType.IvanasHjem => "Ivanas Hjem",
        LokationType.ParkingsPlads => "P-plads",
        LokationType.HaraldNyborg => "Harald Nyborg",
        _ => type.ToString()
    };

    /// <summary>
    /// Viser detaljer om spillerens aktiv opgave
    /// </summary>
    public static void VisOpgaveMenu(SpilStyrer spilStyrer)
    {
        Console.Clear();

        int maxLength = 49;

        string opgaveTitel = spilStyrer.NuværendeOpgave?.Titel ?? "";
        string formattedTitle = opgaveTitel.PadLeft((maxLength + opgaveTitel.Length) / 2).PadRight(maxLength);

        string opgaveBeskrivelse = spilStyrer.NuværendeOpgave?.Beskrivelse ?? "Ingen aktuelle opgaver.";
        string formattedBeskrivelse = opgaveBeskrivelse.PadLeft((maxLength + opgaveBeskrivelse.Length) / 2).PadRight(maxLength);

        Console.WriteLine(
            $"""
            ┌──────────────────── [Opgave] ───────────────────┐
            │                                                 │
            │{formattedTitle}│
            │{formattedBeskrivelse}│
            │                                                 │
            ├─────────────────────────────────────────────────┤
            │ Tryk på en valgfri knap for at fortsætte...     │
            └─────────────────────────────────────────────────┘
            """
        );
    }
}
